using System.Windows.Controls;
using System.Windows.Media;
using BadgeBar.Core.Badges;
using BadgeBar.Core.Geometry;
using BadgeBar.Core.Presentation;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Taskbar;
using BadgeBar.Core.Threading;
using BadgeBar.UnitTests.TestDoubles;
using BadgeBar.ViewModels;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace BadgeBar.UnitTests.ViewModels;

public sealed class BarViewModelTests
{
    private static readonly TaskbarBadge Signal = new("signal", "Signal", 2, "2 unread messages");
    private static readonly TaskbarBadge Outlook = new("outlook", "Outlook", null, "new email");
    private static readonly TaskbarState HiddenTaskbar = new(true, new TaskbarPlacement(ScreenEdge.Bottom, new PixelRect(0, 0, 1920, 1080), 48));

    private readonly IBadgeMonitor _badges = Substitute.For<IBadgeMonitor>();
    private readonly IBarPresenceCoordinator _presence = Substitute.For<IBarPresenceCoordinator>();
    private readonly IDimController _dim = Substitute.For<IDimController>();
    private readonly IPixelShiftController _pixelShift = Substitute.For<IPixelShiftController>();
    private readonly IBarLayoutCalculator _layout = Substitute.For<IBarLayoutCalculator>();
    private readonly IBadgeItemFactory _items = Substitute.For<IBadgeItemFactory>();
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor();
    private readonly FakeTimeProvider _time = new();
    private readonly QueuedDispatcher _dispatcher = new();

    public BarViewModelTests()
    {
        _badges.Current.Returns([]);
        _presence.Current.Returns(new BarPresence(false, ScreenEdge.Bottom, null));
        _items.Create(Arg.Any<TaskbarBadge>()).Returns(call =>
            new BadgeItemViewModel(call.Arg<TaskbarBadge>(), null, TimeSpan.Zero, Substitute.For<IAppActivator>(), _time, new InlineDispatcher()));
    }

    [Fact]
    public void GivenCurrentState_WhenCreated_ThenItIsApplied()
    {
        // Arrange
        _badges.Current.Returns([Signal]);
        _presence.Current.Returns(new BarPresence(true, ScreenEdge.Left, HiddenTaskbar));
        _dim.IsDimmed.Returns(true);

        // Act
        using var bar = CreateBar();

        // Assert
        Assert.Equal(["signal"], bar.Items.Select(i => i.AppId));
        Assert.True(bar.IsBarVisible);
        Assert.True(bar.IsDimmed);
        Assert.Equal(ScreenEdge.Left, bar.Edge);
        Assert.Equal(Orientation.Vertical, bar.Orientation);
    }

    [Fact]
    public void GivenOutOfRangeAppearanceSettings_WhenCreated_ThenTheyAreClamped()
    {
        // Arrange
        var appearance = _settings.CurrentValue.Appearance;
        appearance.IconSize = 4;
        appearance.GlowMinOpacity = 0.8;
        appearance.GlowMaxOpacity = 0.2;
        appearance.BreathingPeriodSeconds = 0;
        appearance.DimmedOpacity = 0;
        appearance.BadgeColor = "#FF00FF00";

        // Act
        using var bar = CreateBar();

        // Assert
        Assert.Equal(8, bar.IconSize);
        Assert.Equal(4, bar.MonogramFontSize);
        Assert.Equal(0.8, bar.GlowMinOpacity);
        Assert.Equal(0.8, bar.GlowMaxOpacity);
        Assert.Equal(TimeSpan.FromSeconds(0.5), bar.BreathingPeriod);
        Assert.Equal(0.05, bar.DimmedOpacity);
        Assert.Equal(Colors.Lime, Assert.IsType<SolidColorBrush>(bar.BadgeBrush).Color);
        Assert.IsType<SolidColorBrush>(bar.BackgroundBrush);
        Assert.IsType<RadialGradientBrush>(bar.GlowBrush);
    }

    [Fact]
    public void GivenABar_WhenSettingsReload_ThenTheyAreAppliedOnTheUiThread()
    {
        // Arrange
        using var bar = CreateBar();

        // Act
        _settings.Set(new TestSettings().Create(s => s.Appearance.IconSize = 48));
        var beforeUiThreadRuns = bar.IconSize;
        _dispatcher.RunAll();

        // Assert
        Assert.Equal(32, beforeUiThreadRuns);
        Assert.Equal(48, bar.IconSize);
    }

    [Fact]
    public void GivenNewBadges_WhenTheyArrive_ThenItemsAreAddedAndTheBarWakes()
    {
        // Arrange
        using var bar = CreateBar();
        _dim.ClearReceivedCalls();

        // Act
        RaiseBadges(Signal, Outlook);

        // Assert
        Assert.Equal(["signal", "outlook"], bar.Items.Select(i => i.AppId));
        _dim.Received(1).NotifyActivity();
    }

    [Fact]
    public void GivenUnchangedCounts_WhenBadgesArrive_ThenTheBarDoesNotWake()
    {
        // Arrange
        _badges.Current.Returns([Signal]);
        using var bar = CreateBar();
        _dim.ClearReceivedCalls();

        // Act
        RaiseBadges(Signal with { Description = "reworded" });

        // Assert
        _dim.DidNotReceive().NotifyActivity();
        Assert.Equal("reworded", bar.Items[0].Description);
    }

    [Fact]
    public void GivenAChangedCount_WhenBadgesArrive_ThenTheBarWakes()
    {
        // Arrange
        _badges.Current.Returns([Signal]);
        using var bar = CreateBar();
        _dim.ClearReceivedCalls();

        // Act
        RaiseBadges(Signal with { Count = 3 });

        // Assert
        _dim.Received(1).NotifyActivity();
    }

    [Fact]
    public void GivenARemovedBadge_WhenTheExitAnimationEnds_ThenTheItemLeaves()
    {
        // Arrange
        _badges.Current.Returns([Signal, Outlook]);
        using var bar = CreateBar();
        var signal = bar.Items[0];

        // Act
        RaiseBadges(Outlook);
        var leavingAndStillListed = signal.IsLeaving && bar.Items.Count == 2;
        RaiseBadges(Outlook);
        _time.Advance(BarViewModel.ExitAnimationDuration);
        _dispatcher.RunAll();

        // Assert
        Assert.True(leavingAndStillListed);
        Assert.Equal(["outlook"], bar.Items.Select(i => i.AppId));
    }

    [Fact]
    public void GivenALeavingItem_WhenItsBadgeReturns_ThenItsRemovalIsCancelled()
    {
        // Arrange
        _badges.Current.Returns([Signal]);
        using var bar = CreateBar();
        var signal = bar.Items[0];
        RaiseBadges();

        // Act
        RaiseBadges(Signal);
        _time.Advance(BarViewModel.ExitAnimationDuration);
        _dispatcher.RunAll();

        // Assert
        Assert.Same(signal, Assert.Single(bar.Items));
        Assert.False(signal.IsLeaving);
    }

    [Fact]
    public void GivenAQueuedRemoval_WhenTheBadgeReturnsFirst_ThenTheRemovalIsIgnored()
    {
        // Arrange
        _badges.Current.Returns([Signal]);
        using var bar = CreateBar();
        RaiseBadges();
        _time.Advance(BarViewModel.ExitAnimationDuration);

        // Act
        RaiseBadges(Signal);
        _dispatcher.RunAll();

        // Assert
        Assert.Single(bar.Items);
    }

    [Fact]
    public void GivenANewPresence_WhenItArrives_ThenVisibilityAndEdgeFollowIt()
    {
        // Arrange
        using var bar = CreateBar();

        // Act
        RaisePresence(new BarPresence(true, ScreenEdge.Top, HiddenTaskbar));
        var visibleOnTop = (bar.IsBarVisible, bar.Edge, bar.Orientation);
        RaisePresence(new BarPresence(false, ScreenEdge.Right, null));

        // Assert
        Assert.Equal((true, ScreenEdge.Top, Orientation.Horizontal), visibleOnTop);
        Assert.False(bar.IsBarVisible);
        Assert.Equal(ScreenEdge.Right, bar.Edge);
    }

    [Fact]
    public void GivenTheDimController_WhenItDims_ThenTheBarDims()
    {
        // Arrange
        using var bar = CreateBar();

        // Act
        _dim.Changed += Raise.EventWith(new ValueChangedEventArgs<bool>(true));

        // Assert
        Assert.True(bar.IsDimmed);
    }

    [Fact]
    public void GivenASizeAndATaskbar_WhenBothAreKnown_ThenTheWindowIsPositioned()
    {
        // Arrange
        _layout.Calculate(ScreenEdge.Top, HiddenTaskbar, new PixelSize(300, 90), 1.5, BarViewModel.WindowPadding).Returns(new PixelPoint(10, 20));
        using var bar = CreateBar();

        // Act
        bar.UpdateWindowSize(200, 60, 1.5);
        var beforeTaskbarKnown = bar.WindowPosition;
        RaisePresence(new BarPresence(true, ScreenEdge.Top, HiddenTaskbar));

        // Assert
        Assert.Null(beforeTaskbarKnown);
        Assert.Equal(new PixelPoint(10, 20), bar.WindowPosition);
    }

    [Theory]
    [InlineData(0, 60)]
    [InlineData(200, 0)]
    public void GivenAnEmptySize_WhenUpdatingTheWindowSize_ThenTheWindowIsNotPositioned(double width, double height)
    {
        // Arrange
        _presence.Current.Returns(new BarPresence(true, ScreenEdge.Bottom, HiddenTaskbar));
        using var bar = CreateBar();

        // Act
        bar.UpdateWindowSize(width, height, 1);

        // Assert
        Assert.Null(bar.WindowPosition);
        _layout.DidNotReceiveWithAnyArgs().Calculate(default, default!, default, default, default);
    }

    [Fact]
    public void GivenAnInvalidDpiScale_WhenUpdatingTheWindowSize_ThenAScaleOfOneIsUsed()
    {
        // Arrange
        _presence.Current.Returns(new BarPresence(true, ScreenEdge.Bottom, HiddenTaskbar));
        using var bar = CreateBar();

        // Act
        bar.UpdateWindowSize(200, 60, 0);

        // Assert
        _layout.Received(1).Calculate(ScreenEdge.Bottom, HiddenTaskbar, new PixelSize(200, 60), 1, BarViewModel.WindowPadding);
    }

    [Fact]
    public void GivenAPositionedBar_WhenThePixelShiftMoves_ThenTheWindowIsRepositioned()
    {
        // Arrange
        _presence.Current.Returns(new BarPresence(true, ScreenEdge.Bottom, HiddenTaskbar));
        using var bar = CreateBar();
        bar.UpdateWindowSize(200, 60, 1);
        _layout.ClearReceivedCalls();

        // Act
        _pixelShift.Changed += Raise.EventWith(new ValueChangedEventArgs<PixelPoint>(new PixelPoint(1, 1)));

        // Assert
        _layout.Received(1).Calculate(ScreenEdge.Bottom, HiddenTaskbar, new PixelSize(200, 60), 1, BarViewModel.WindowPadding);
    }

    [Fact]
    public void GivenABarWithPendingRemovals_WhenDisposed_ThenItStopsListeningAndCleansUp()
    {
        // Arrange
        _badges.Current.Returns([Signal, Outlook]);
        var bar = CreateBar();
        RaiseBadges(Outlook);

        // Act
        bar.Dispose();
        RaiseBadges();
        RaisePresence(new BarPresence(true, ScreenEdge.Bottom, HiddenTaskbar));
        _time.Advance(TimeSpan.FromSeconds(5));
        _dispatcher.RunAll();

        // Assert
        Assert.Equal(2, bar.Items.Count);
        Assert.False(bar.IsBarVisible);
        Assert.Equal(0, _settings.ListenerCount);
    }

    [Fact]
    public void GivenSettingsThatCannotBeWatched_WhenDisposed_ThenNothingFails()
    {
        // Arrange
        var settings = Substitute.For<IOptionsMonitor<BadgeBarSettings>>();
        settings.CurrentValue.Returns(new TestSettings().Create());
        settings.OnChange(Arg.Any<Action<BadgeBarSettings, string?>>()).Returns((IDisposable?)null);
        var bar = new BarViewModel(_badges, _presence, _dim, _pixelShift, _layout, _items, new BrushFactory(), settings, _time, _dispatcher);

        // Act
        var exception = Record.Exception(bar.Dispose);

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void GivenNoSettings_WhenCreated_ThenThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new BarViewModel(
            _badges, _presence, _dim, _pixelShift, _layout, _items, new BrushFactory(), null!, _time, _dispatcher));
    }

    private void RaiseBadges(params TaskbarBadge[] badges) =>
        _badges.BadgesChanged += Raise.EventWith(new ValueChangedEventArgs<IReadOnlyList<TaskbarBadge>>(badges));

    private void RaisePresence(BarPresence presence) =>
        _presence.PresenceChanged += Raise.EventWith(new ValueChangedEventArgs<BarPresence>(presence));

    private BarViewModel CreateBar() =>
        new(_badges, _presence, _dim, _pixelShift, _layout, _items, new BrushFactory(), _settings, _time, _dispatcher);
}
