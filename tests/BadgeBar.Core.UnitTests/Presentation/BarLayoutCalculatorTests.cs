using BadgeBar.Core.Geometry;
using BadgeBar.Core.Presentation;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Taskbar;
using BadgeBar.UnitTests.TestDoubles;

namespace BadgeBar.Core.UnitTests.Presentation;

public sealed class BarLayoutCalculatorTests
{
    private static readonly PixelRect Monitor = new(0, 0, 3440, 1440);
    private static readonly PixelSize Window = new(200, 80);

    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor(s => s.Appearance.EdgeMargin = 6);
    private readonly IPixelShiftController _pixelShift = Substitute.For<IPixelShiftController>();

    [Theory]
    [InlineData(ScreenEdge.Bottom, 1620, 1366)]
    [InlineData(ScreenEdge.Top, 1620, -6)]
    [InlineData(ScreenEdge.Left, -6, 680)]
    [InlineData(ScreenEdge.Right, 3246, 680)]
    public void GivenAHiddenTaskbar_WhenCalculating_ThenTheBarIsCentredAlongItsEdge(ScreenEdge barEdge, int x, int y)
    {
        // Arrange
        var taskbar = new TaskbarState(true, new TaskbarPlacement(ScreenEdge.Bottom, Monitor, 48));

        // Act
        var position = CreateCalculator().Calculate(barEdge, taskbar, Window, dpiScale: 1, windowPadding: 12);

        // Assert
        Assert.Equal(new PixelPoint(x, y), position);
    }

    [Fact]
    public void GivenAShownTaskbarOnTheSameEdge_WhenCalculating_ThenTheBarSitsBeyondIt()
    {
        // Arrange
        var taskbar = new TaskbarState(false, new TaskbarPlacement(ScreenEdge.Bottom, Monitor, 48));

        // Act
        var position = CreateCalculator().Calculate(ScreenEdge.Bottom, taskbar, Window, dpiScale: 1, windowPadding: 12);

        // Assert
        Assert.Equal(new PixelPoint(1620, 1366 - 48), position);
    }

    [Fact]
    public void GivenAShownTaskbarOnAnotherEdge_WhenCalculating_ThenTheBarIgnoresIt()
    {
        // Arrange
        var taskbar = new TaskbarState(false, new TaskbarPlacement(ScreenEdge.Bottom, Monitor, 48));

        // Act
        var position = CreateCalculator().Calculate(ScreenEdge.Top, taskbar, Window, dpiScale: 1, windowPadding: 12);

        // Assert
        Assert.Equal(new PixelPoint(1620, -6), position);
    }

    [Fact]
    public void GivenDpiOffsetAndPixelShift_WhenCalculating_ThenAllAreApplied()
    {
        // Arrange
        _settings.CurrentValue.Appearance.OffsetX = 10;
        _settings.CurrentValue.Appearance.OffsetY = -4;
        _pixelShift.Offset.Returns(new PixelPoint(2, -1));
        var monitor = new PixelRect(1920, 0, 3840, 1080);
        var taskbar = new TaskbarState(true, new TaskbarPlacement(ScreenEdge.Bottom, monitor, 72));

        // Act
        var position = CreateCalculator().Calculate(ScreenEdge.Bottom, taskbar, Window, dpiScale: 1.5, windowPadding: 4);

        // Assert
        // Margin (6 - 4) * 1.5 = 3; offset (15, -6); shift (2, -1).
        Assert.Equal(new PixelPoint(1920 + 860 + 15 + 2, 1080 - 3 - 80 - 6 - 1), position);
    }

    [Fact]
    public void GivenNoTaskbar_WhenCalculating_ThenThrows()
    {
        // Arrange
        var calculator = CreateCalculator();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => calculator.Calculate(ScreenEdge.Bottom, null!, Window, 1, 0));
    }

    private BarLayoutCalculator CreateCalculator() => new(_settings, _pixelShift);
}
