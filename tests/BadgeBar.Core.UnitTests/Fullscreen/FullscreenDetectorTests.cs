using BadgeBar.Core.Fullscreen;
using BadgeBar.Core.Geometry;
using BadgeBar.Core.Native;

namespace BadgeBar.Core.UnitTests.Fullscreen;

public sealed class FullscreenDetectorTests
{
    private const nint Game = 77;
    private static readonly PixelRect Monitor = new(0, 0, 3440, 1440);

    private readonly IUserNotificationState _state = Substitute.For<IUserNotificationState>();
    private readonly IWindowInspector _windows = Substitute.For<IWindowInspector>();

    public FullscreenDetectorTests()
    {
        _windows.GetForegroundWindow().Returns(Game);
        _windows.GetClassName(Game).Returns("UnityWndClass");
        _windows.GetWindowBounds(Game).Returns(Monitor);
        _windows.GetMonitorBounds(Game).Returns(Monitor);
    }

    [Fact]
    public void GivenWindowsReportsBusy_WhenDetecting_ThenItIsFullscreen()
    {
        // Arrange
        _state.IsFullscreenOrBusy().Returns(true);
        _windows.GetForegroundWindow().Returns(0);

        // Act
        var fullscreen = CreateDetector().IsFullscreenActive();

        // Assert
        Assert.True(fullscreen);
    }

    [Fact]
    public void GivenAWindowCoveringItsMonitor_WhenDetecting_ThenItIsFullscreen()
    {
        // Arrange
        var detector = CreateDetector();

        // Act
        var fullscreen = detector.IsFullscreenActive();

        // Assert
        Assert.True(fullscreen);
    }

    [Fact]
    public void GivenNoForegroundWindow_WhenDetecting_ThenItIsNotFullscreen()
    {
        // Arrange
        _windows.GetForegroundWindow().Returns(0);

        // Act
        var fullscreen = CreateDetector().IsFullscreenActive();

        // Assert
        Assert.False(fullscreen);
    }

    [Theory]
    [InlineData("Progman")]
    [InlineData("WorkerW")]
    [InlineData("shell_traywnd")]
    public void GivenTheDesktopOrShellInFront_WhenDetecting_ThenItIsNotFullscreen(string className)
    {
        // Arrange
        _windows.GetClassName(Game).Returns(className);

        // Act
        var fullscreen = CreateDetector().IsFullscreenActive();

        // Assert
        Assert.False(fullscreen);
    }

    [Fact]
    public void GivenAMaximisedWindow_WhenDetecting_ThenItIsNotFullscreen()
    {
        // Arrange
        _windows.IsMaximized(Game).Returns(true);

        // Act
        var fullscreen = CreateDetector().IsFullscreenActive();

        // Assert
        Assert.False(fullscreen);
    }

    [Fact]
    public void GivenASmallerWindow_WhenDetecting_ThenItIsNotFullscreen()
    {
        // Arrange
        _windows.GetWindowBounds(Game).Returns(new PixelRect(100, 100, 1000, 800));

        // Act
        var fullscreen = CreateDetector().IsFullscreenActive();

        // Assert
        Assert.False(fullscreen);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void GivenUnreadableBounds_WhenDetecting_ThenItIsNotFullscreen(bool windowReadable, bool monitorReadable)
    {
        // Arrange
        _windows.GetWindowBounds(Game).Returns(windowReadable ? Monitor : null);
        _windows.GetMonitorBounds(Game).Returns(monitorReadable ? Monitor : null);

        // Act
        var fullscreen = CreateDetector().IsFullscreenActive();

        // Assert
        Assert.False(fullscreen);
    }

    private FullscreenDetector CreateDetector() => new(_state, _windows);
}
