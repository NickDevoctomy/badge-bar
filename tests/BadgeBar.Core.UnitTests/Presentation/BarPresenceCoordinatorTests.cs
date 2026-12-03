using BadgeBar.Core.Badges;
using BadgeBar.Core.Fullscreen;
using BadgeBar.Core.Geometry;
using BadgeBar.Core.Presentation;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Taskbar;
using BadgeBar.Core.Threading;
using BadgeBar.UnitTests.TestDoubles;

namespace BadgeBar.Core.UnitTests.Presentation;

public sealed class BarPresenceCoordinatorTests
{
    private static readonly TaskbarPlacement BottomTaskbar = new(ScreenEdge.Bottom, new PixelRect(0, 0, 1920, 1080), 48);
    private static readonly TaskbarState HiddenTaskbar = new(true, BottomTaskbar);
    private static readonly TaskbarState ShownTaskbar = new(false, BottomTaskbar);
    private static readonly TaskbarBadge Signal = new("signal", "Signal", 1, "1 unread message");

    private readonly ITaskbarTracker _taskbar = Substitute.For<ITaskbarTracker>();
    private readonly IFullscreenMonitor _fullscreen = Substitute.For<IFullscreenMonitor>();
    private readonly IBadgeMonitor _badges = Substitute.For<IBadgeMonitor>();
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor();
    private readonly QueuedDispatcher _dispatcher = new();
    private readonly List<BarPresence> _raised = [];

    public BarPresenceCoordinatorTests()
    {
        _taskbar.Current.Returns(HiddenTaskbar);
        _badges.Current.Returns([Signal]);
    }

    [Fact]
    public void GivenAHiddenTaskbarAndABadge_WhenStarted_ThenTheBarIsShownOnTheTaskbarsEdge()
    {
        // Arrange
        using var coordinator = CreateCoordinator();

        // Act
        coordinator.Start();

        // Assert
        Assert.Equal(new BarPresence(true, ScreenEdge.Bottom, HiddenTaskbar), coordinator.Current);
        Assert.Single(_raised);
    }

    [Fact]
    public void GivenNoSubscribers_WhenStarted_ThenThePresenceIsStillWorkedOut()
    {
        // Arrange
        using var coordinator = new BarPresenceCoordinator(_taskbar, _fullscreen, _badges, _settings, _dispatcher);

        // Act
        coordinator.Start();

        // Assert
        Assert.True(coordinator.Current.IsVisible);
    }

    [Fact]
    public void GivenAShownTaskbar_WhenStarted_ThenTheBarIsHidden()
    {
        // Arrange
        _taskbar.Current.Returns(ShownTaskbar);
        using var coordinator = CreateCoordinator();

        // Act
        coordinator.Start();

        // Assert
        Assert.Equal(new BarPresence(false, ScreenEdge.Bottom, ShownTaskbar), coordinator.Current);
    }

    [Fact]
    public void GivenAShownTaskbarAndHidingTurnedOff_WhenStarted_ThenTheBarIsShown()
    {
        // Arrange
        _settings.CurrentValue.Behavior.HideWhenTaskbarShown = false;
        _taskbar.Current.Returns(ShownTaskbar);
        using var coordinator = CreateCoordinator();

        // Act
        coordinator.Start();

        // Assert
        Assert.True(coordinator.Current.IsVisible);
    }

    [Fact]
    public void GivenNoTaskbarFound_WhenStarted_ThenTheBarStaysHiddenOnTheBottomEdge()
    {
        // Arrange
        _taskbar.Current.Returns((TaskbarState?)null);
        using var coordinator = CreateCoordinator();

        // Act
        coordinator.Start();

        // Assert
        Assert.Equal(new BarPresence(false, ScreenEdge.Bottom, null), coordinator.Current);
        Assert.Empty(_raised);
    }

    [Theory]
    [InlineData(BarPosition.Bottom, ScreenEdge.Bottom)]
    [InlineData(BarPosition.Top, ScreenEdge.Top)]
    [InlineData(BarPosition.Left, ScreenEdge.Left)]
    [InlineData(BarPosition.Right, ScreenEdge.Right)]
    public void GivenAChosenPosition_WhenStarted_ThenTheBarUsesThatEdge(BarPosition position, ScreenEdge expected)
    {
        // Arrange
        _settings.CurrentValue.Appearance.BarPosition = position;
        using var coordinator = CreateCoordinator();

        // Act
        coordinator.Start();

        // Assert
        Assert.Equal(expected, coordinator.Current.Edge);
    }

    [Fact]
    public void GivenAFullscreenApp_WhenStarted_ThenTheBarIsHidden()
    {
        // Arrange
        _fullscreen.IsFullscreen.Returns(true);
        using var coordinator = CreateCoordinator();

        // Act
        coordinator.Start();

        // Assert
        Assert.False(coordinator.Current.IsVisible);
    }

    [Fact]
    public void GivenNoBadges_WhenStarted_ThenTheBarIsHidden()
    {
        // Arrange
        _badges.Current.Returns([]);
        using var coordinator = CreateCoordinator();

        // Act
        coordinator.Start();

        // Assert
        Assert.False(coordinator.Current.IsVisible);
    }

    [Fact]
    public void GivenAStartedCoordinator_WhenInputsChange_ThenThePresenceIsWorkedOutAgain()
    {
        // Arrange
        using var coordinator = CreateCoordinator();
        coordinator.Start();

        // Act
        _taskbar.Current.Returns(ShownTaskbar);
        _taskbar.StateChanged += Raise.EventWith(new ValueChangedEventArgs<TaskbarState>(ShownTaskbar));
        var afterTaskbarShown = coordinator.Current.IsVisible;

        _taskbar.Current.Returns(HiddenTaskbar);
        _fullscreen.IsFullscreen.Returns(true);
        _fullscreen.Changed += Raise.EventWith(new ValueChangedEventArgs<bool>(true));
        var afterFullscreen = coordinator.Current.IsVisible;

        _fullscreen.IsFullscreen.Returns(false);
        _badges.BadgesChanged += Raise.EventWith(new ValueChangedEventArgs<IReadOnlyList<TaskbarBadge>>([Signal]));
        var afterBadges = coordinator.Current.IsVisible;

        // Assert
        Assert.False(afterTaskbarShown);
        Assert.False(afterFullscreen);
        Assert.True(afterBadges);
    }

    [Fact]
    public void GivenAStartedCoordinator_WhenSettingsChange_ThenThePresenceIsWorkedOutOnTheUiThread()
    {
        // Arrange
        using var coordinator = CreateCoordinator();
        coordinator.Start();

        // Act
        _settings.Set(new TestSettings().Create(s => s.Appearance.BarPosition = BarPosition.Top));
        var beforeUiThreadRuns = coordinator.Current.Edge;
        _dispatcher.RunAll();

        // Assert
        Assert.Equal(ScreenEdge.Bottom, beforeUiThreadRuns);
        Assert.Equal(ScreenEdge.Top, coordinator.Current.Edge);
    }

    [Fact]
    public void GivenAnUnchangedPresence_WhenInputsChange_ThenNothingIsRaised()
    {
        // Arrange
        using var coordinator = CreateCoordinator();
        coordinator.Start();

        // Act
        _badges.BadgesChanged += Raise.EventWith(new ValueChangedEventArgs<IReadOnlyList<TaskbarBadge>>([Signal]));

        // Assert
        Assert.Single(_raised);
    }

    [Fact]
    public void GivenAStartedCoordinator_WhenStartedAgain_ThenItDoesNotSubscribeTwice()
    {
        // Arrange
        using var coordinator = CreateCoordinator();

        // Act
        coordinator.Start();
        coordinator.Start();
        _badges.BadgesChanged += Raise.EventWith(new ValueChangedEventArgs<IReadOnlyList<TaskbarBadge>>([]));

        // Assert
        _ = _badges.Received(2).Current;
        Assert.Equal(1, _settings.ListenerCount);
    }

    [Fact]
    public void GivenAStartedCoordinator_WhenDisposed_ThenItStopsListening()
    {
        // Arrange
        var coordinator = CreateCoordinator();
        coordinator.Start();

        // Act
        coordinator.Dispose();
        _taskbar.Current.Returns(ShownTaskbar);
        _taskbar.StateChanged += Raise.EventWith(new ValueChangedEventArgs<TaskbarState>(ShownTaskbar));

        // Assert
        Assert.True(coordinator.Current.IsVisible);
        Assert.Equal(0, _settings.ListenerCount);
    }

    [Fact]
    public void GivenAnUnstartedCoordinator_WhenDisposed_ThenNothingFails()
    {
        // Arrange
        var coordinator = CreateCoordinator();

        // Act
        var exception = Record.Exception(coordinator.Dispose);

        // Assert
        Assert.Null(exception);
    }

    private BarPresenceCoordinator CreateCoordinator()
    {
        var coordinator = new BarPresenceCoordinator(_taskbar, _fullscreen, _badges, _settings, _dispatcher);
        coordinator.PresenceChanged += (_, e) => _raised.Add(e.Value);
        return coordinator;
    }
}
