using BadgeBar.Core.Icons;

namespace BadgeBar.Core.UnitTests.Icons;

public sealed class IconBitmapTests
{
    [Fact]
    public void GivenABitmap_WhenReadingStride_ThenItIsFourBytesPerPixel()
    {
        // Arrange
        var bitmap = new IconBitmap(16, 8, new byte[16 * 8 * 4]);

        // Act
        var stride = bitmap.Stride;

        // Assert
        Assert.Equal(64, stride);
    }
}
