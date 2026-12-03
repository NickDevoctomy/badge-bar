using BadgeBar.Core.Geometry;

namespace BadgeBar.Core.UnitTests.Geometry;

public sealed class PixelRectTests
{
    [Fact]
    public void GivenEdges_WhenReadingSize_ThenWidthAndHeightAreDerived()
    {
        // Arrange
        var rect = new PixelRect(10, 20, 110, 70);

        // Act
        var width = rect.Width;
        var height = rect.Height;

        // Assert
        Assert.Equal(100, width);
        Assert.Equal(50, height);
    }

    [Theory]
    [InlineData(0, 0, 10, 10, false)]
    [InlineData(0, 0, 0, 10, true)]
    [InlineData(0, 0, 10, 0, true)]
    [InlineData(10, 10, 0, 0, true)]
    public void GivenARect_WhenCheckingIsEmpty_ThenOnlyRectsWithoutAreaAreEmpty(int left, int top, int right, int bottom, bool expected)
    {
        // Arrange
        var rect = new PixelRect(left, top, right, bottom);

        // Act
        var isEmpty = rect.IsEmpty;

        // Assert
        Assert.Equal(expected, isEmpty);
    }

    [Fact]
    public void GivenOverlappingRects_WhenIntersecting_ThenReturnsTheOverlap()
    {
        // Arrange
        var a = new PixelRect(0, 0, 100, 100);
        var b = new PixelRect(50, 90, 150, 200);

        // Act
        var overlap = a.Intersect(b);

        // Assert
        Assert.Equal(new PixelRect(50, 90, 100, 100), overlap);
    }

    [Fact]
    public void GivenSeparateRects_WhenIntersecting_ThenReturnsTheEmptyDefault()
    {
        // Arrange
        var a = new PixelRect(0, 0, 100, 100);
        var b = new PixelRect(0, 200, 100, 300);

        // Act
        var overlap = a.Intersect(b);

        // Assert
        Assert.Equal(default, overlap);
    }

    [Theory]
    [InlineData(0, 0, 100, 100, true)]
    [InlineData(-8, -8, 108, 108, true)]
    [InlineData(1, 0, 100, 100, false)]
    [InlineData(0, 1, 100, 100, false)]
    [InlineData(0, 0, 99, 100, false)]
    [InlineData(0, 0, 100, 99, false)]
    public void GivenARect_WhenCheckingCovers_ThenEveryEdgeMustReach(int left, int top, int right, int bottom, bool expected)
    {
        // Arrange
        var monitor = new PixelRect(0, 0, 100, 100);
        var rect = new PixelRect(left, top, right, bottom);

        // Act
        var covers = rect.Covers(monitor);

        // Assert
        Assert.Equal(expected, covers);
    }
}
