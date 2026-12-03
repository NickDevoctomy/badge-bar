using BadgeBar.Core.Geometry;
using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Taskbar;
using BadgeBar.Core.Threading;
using BadgeBar.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace BadgeBar.Core.UnitTests.Taskbar;

public sealed class TaskbarTrackerTests
{
    private const nint Taskbar = 100;
    private const int ExplorerPid = 4242;

    private static readonly PixelRect Monitor = new(0, 0, 3440, 1440);
    private static readonly PixelRect Shown = new(0, 1392, 3440, 1440);
    private static readonly PixelRect Hidden = new(0, 1438, 3440, 1486);
    private static readonly TaskbarPlacement Bottom = new(ScreenEdge.Bottom, Monitor, 48);

    private readonly IWindowInspector _windows = Substitute.For<IWindowInspector>();
    private readonly IWinEventHookFactory _hooks = Substitute.For<IWinEventHookFactory>();
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor();
    private readonly FakeTimeProvider _time = new();
    private readonly List<IDisposable> _installedHooks = [];
    private readonly List<TaskbarState> _published = [];
    private Action<nint>? _onLocationChanged;

    public TaskbarTrackerTests()
    {
        _windows.FindTopLevelWindow("Shell_TrayWnd").Returns(Taskbar);
        _windows.GetProcessId(Taskbar).Returns(ExplorerPid);
        _windows.GetMonitorBounds(Taskbar).Returns(Monitor);
        _windows.GetWindowBounds(Taskbar).Returns(Shown);
        _hooks.HookLocationChanges(Arg.Any<int>(), Arg.Any<Action<nint>>()).Returns(call =>
        {
            _onLocationChanged = call.Arg<Action<nint>>();
            var hook = Substitute.For<IDisposable>();
            _installedHooks.Add(hook);
            return hook;
        });
    }

    [Fact]
    public void GivenAShownTaskbar_WhenStarted_ThenItIsPublishedAtOnceAndHooked()
    {
        // Arrange
        using var tracker = CreateTracker();

        // Act
        tracker.Start();

        // Assert
        Assert.Equal(new TaskbarState(false, Bottom), tracker.Current);
        Assert.Single(_published);
        _hooks.Received(1).HookLocationChanges(ExplorerPid, Arg.Any<Action<nint>>());
    }

    [Fact]
    public void GivenTheTaskbarHides_WhenTheDebounceElapses_ThenHiddenIsPublished()
    {
        // Arrange
        using var tracker = CreateTracker();
        tracker.Start();

        // Act
        MoveTaskbar(Hidden);
        var beforeDebounce = tracker.Current!.IsHidden;
        _time.Advance(TimeSpan.FromMilliseconds(50));

        // Assert
        Assert.False(beforeDebounce);
        Assert.True(tracker.Current.IsHidden);
        Assert.Equal(2, _published.Count);
    }

    [Fact]
    public void GivenAPendingHiddenState_WhenTheSameStateArrivesAgain_ThenTheDebounceIsNotRestarted()
    {
        // Arrange
        using var tracker = CreateTracker();
        tracker.Start();
        MoveTaskbar(Hidden);
        _time.Advance(TimeSpan.FromMilliseconds(40));

        // Act
        MoveTaskbar(Hidden);
        _time.Advance(TimeSpan.FromMilliseconds(10));

        // Assert
        Assert.True(tracker.Current!.IsHidden);
    }

    [Fact]
    public void GivenAPendingHiddenState_WhenTheTaskbarReturns_ThenHiddenIsNeverPublished()
    {
        // Arrange
        using var tracker = CreateTracker();
        tracker.Start();
        MoveTaskbar(Hidden);

        // Act
        MoveTaskbar(Shown);
        _time.Advance(TimeSpan.FromSeconds(1));

        // Assert
        Assert.Single(_published);
        Assert.False(tracker.Current!.IsHidden);
    }

    [Fact]
    public void GivenAHiddenTaskbar_WhenItIsShown_ThenShownIsPublishedAtOnce()
    {
        // Arrange
        _windows.GetWindowBounds(Taskbar).Returns(Hidden);
        using var tracker = CreateTracker();
        tracker.Start();
        _time.Advance(TimeSpan.FromMilliseconds(50));

        // Act
        MoveTaskbar(Shown);

        // Assert
        Assert.False(tracker.Current!.IsHidden);
    }

    [Fact]
    public void GivenAPublishedHiddenState_WhenItIsSeenAgain_ThenItIsNotRepublished()
    {
        // Arrange
        _windows.GetWindowBounds(Taskbar).Returns(Hidden);
        using var tracker = CreateTracker();
        tracker.Start();
        _time.Advance(TimeSpan.FromMilliseconds(50));

        // Act
        MoveTaskbar(Hidden);
        _time.Advance(TimeSpan.FromSeconds(1));

        // Assert
        Assert.Single(_published);
    }

    [Fact]
    public void GivenAnotherWindowMoves_WhenTheHookFires_ThenItIsIgnored()
    {
        // Arrange
        using var tracker = CreateTracker();
        tracker.Start();
        _windows.GetWindowBounds(Taskbar).Returns(Hidden);

        // Act
        _onLocationChanged!(999);
        _time.Advance(TimeSpan.FromMilliseconds(50));

        // Assert
        Assert.False(tracker.Current!.IsHidden);
    }

    [Fact]
    public void GivenAMissedHookEvent_WhenTheFallbackPollRuns_ThenTheChangeIsCaught()
    {
        // Arrange
        using var tracker = CreateTracker();
        tracker.Start();
        _windows.GetWindowBounds(Taskbar).Returns(Hidden);

        // Act
        _time.Advance(TimeSpan.FromSeconds(1));
        _time.Advance(TimeSpan.FromMilliseconds(50));

        // Assert
        Assert.True(tracker.Current!.IsHidden);
    }

    [Fact]
    public void GivenExplorerRestarted_WhenPolled_ThenTheHookIsReinstalled()
    {
        // Arrange
        using var tracker = CreateTracker();
        tracker.Start();

        // Act
        _windows.GetProcessId(Taskbar).Returns(5000);
        _time.Advance(TimeSpan.FromSeconds(1));

        // Assert
        _installedHooks[0].Received(1).Dispose();
        _hooks.Received(1).HookLocationChanges(5000, Arg.Any<Action<nint>>());
    }

    [Fact]
    public void GivenTheTaskbarDisappears_WhenPolled_ThenTheHookIsRemovedUntilItReturns()
    {
        // Arrange
        using var tracker = CreateTracker();
        tracker.Start();

        // Act
        _windows.FindTopLevelWindow("Shell_TrayWnd").Returns(0);
        _time.Advance(TimeSpan.FromSeconds(1));
        _time.Advance(TimeSpan.FromSeconds(1));
        var removed = _installedHooks[0].ReceivedCalls().Count();
        _windows.FindTopLevelWindow("Shell_TrayWnd").Returns(Taskbar);
        _time.Advance(TimeSpan.FromSeconds(1));

        // Assert
        Assert.Equal(1, removed);
        Assert.Equal(2, _installedHooks.Count);
    }

    [Fact]
    public void GivenNoTaskbar_WhenStarted_ThenNothingIsPublished()
    {
        // Arrange
        _windows.FindTopLevelWindow("Shell_TrayWnd").Returns(0);
        using var tracker = CreateTracker();

        // Act
        tracker.Start();

        // Assert
        Assert.Null(tracker.Current);
        _hooks.DidNotReceiveWithAnyArgs().HookLocationChanges(default, default!);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void GivenUnreadableBounds_WhenStarted_ThenNothingIsPublished(bool windowReadable, bool monitorReadable)
    {
        // Arrange
        _windows.GetWindowBounds(Taskbar).Returns(windowReadable ? Shown : null);
        _windows.GetMonitorBounds(Taskbar).Returns(monitorReadable ? Monitor : null);
        using var tracker = CreateTracker();

        // Act
        tracker.Start();

        // Assert
        Assert.Null(tracker.Current);
    }

    [Fact]
    public void GivenAQueuedDebounce_WhenTheTaskbarReturnsBeforeItRuns_ThenItDoesNothing()
    {
        // Arrange
        var dispatcher = new QueuedDispatcher();
        using var tracker = CreateTracker(dispatcher);
        tracker.Start();
        MoveTaskbar(Hidden);
        _time.Advance(TimeSpan.FromMilliseconds(50));

        // Act
        MoveTaskbar(Shown);
        dispatcher.RunAll();

        // Assert
        Assert.Single(_published);
    }

    [Fact]
    public void GivenAStartedTracker_WhenStartedAgain_ThenItIsNotHookedTwice()
    {
        // Arrange
        using var tracker = CreateTracker();

        // Act
        tracker.Start();
        tracker.Start();

        // Assert
        _hooks.Received(1).HookLocationChanges(ExplorerPid, Arg.Any<Action<nint>>());
    }

    [Fact]
    public void GivenNoSubscribers_WhenStarted_ThenTheStateIsStillTracked()
    {
        // Arrange
        using var tracker = new TaskbarTracker(
            _windows, _hooks, new TaskbarGeometryAnalyzer(), _settings, _time, new InlineDispatcher(), NullLogger<TaskbarTracker>.Instance);

        // Act
        tracker.Start();

        // Assert
        Assert.NotNull(tracker.Current);
    }

    [Fact]
    public void GivenQueuedWork_WhenDisposed_ThenTrackingStopsAndTheHookIsRemoved()
    {
        // Arrange
        var dispatcher = new QueuedDispatcher();
        var tracker = CreateTracker(dispatcher);
        tracker.Start();
        MoveTaskbar(Hidden);
        _time.Advance(TimeSpan.FromSeconds(1));

        // Act
        tracker.Dispose();
        dispatcher.RunAll();

        // Assert
        _installedHooks[0].Received(1).Dispose();
        Assert.Single(_published);
    }

    [Fact]
    public void GivenAnUnstartedTracker_WhenDisposed_ThenNothingFails()
    {
        // Arrange
        var tracker = CreateTracker();

        // Act
        var exception = Record.Exception(tracker.Dispose);

        // Assert
        Assert.Null(exception);
    }

    private void MoveTaskbar(PixelRect bounds)
    {
        _windows.GetWindowBounds(Taskbar).Returns(bounds);
        _onLocationChanged!(Taskbar);
    }

    private TaskbarTracker CreateTracker(IUiDispatcher? dispatcher = null)
    {
        var tracker = new TaskbarTracker(
            _windows,
            _hooks,
            new TaskbarGeometryAnalyzer(),
            _settings,
            _time,
            dispatcher ?? new InlineDispatcher(),
            NullLogger<TaskbarTracker>.Instance);
        tracker.StateChanged += (_, e) => _published.Add(e.Value);
        return tracker;
    }
}
