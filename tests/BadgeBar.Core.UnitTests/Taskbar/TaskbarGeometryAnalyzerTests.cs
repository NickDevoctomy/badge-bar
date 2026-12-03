using BadgeBar.Core.Geometry;
using BadgeBar.Core.Taskbar;

namespace BadgeBar.Core.UnitTests.Taskbar;

public sealed class TaskbarGeometryAnalyzerTests
{
    private static readonly PixelRect Monitor = new(0, 0, 3440, 1440);

    [Theory]
    [InlineData(0, 1392, 3440, 1440, ScreenEdge.Bottom, false, 48)]
    [InlineData(0, 1438, 3440, 1486, ScreenEdge.Bottom, true, 48)]
    [InlineData(0, 1436, 3440, 1484, ScreenEdge.Bottom, true, 48)]
    [InlineData(0, 1435, 3440, 1483, ScreenEdge.Bottom, false, 48)]
    [InlineData(0, 0, 3440, 48, ScreenEdge.Top, false, 48)]
    [InlineData(0, -46, 3440, 2, ScreenEdge.Top, true, 48)]
    [InlineData(0, 0, 60, 1440, ScreenEdge.Left, false, 60)]
    [InlineData(-58, 0, 2, 1440, ScreenEdge.Left, true, 60)]
    [InlineData(3380, 0, 3440, 1440, ScreenEdge.Right, false, 60)]
    [InlineData(3438, 0, 3498, 1440, ScreenEdge.Right, true, 60)]
    [InlineData(0, 1500, 3440, 1548, ScreenEdge.Bottom, true, 48)]
    public void GivenTaskbarBounds_WhenAnalyzing_ThenEdgeHiddenStateAndThicknessAreFound(
        int left, int top, int right, int bottom, ScreenEdge edge, bool hidden, int thickness)
    {
        // Arrange
        var analyzer = new TaskbarGeometryAnalyzer();

        // Act
        var state = analyzer.Analyze(new PixelRect(left, top, right, bottom), Monitor, hiddenThreshold: 4);

        // Assert
        Assert.Equal(new TaskbarState(hidden, new TaskbarPlacement(edge, Monitor, thickness)), state);
    }
}
