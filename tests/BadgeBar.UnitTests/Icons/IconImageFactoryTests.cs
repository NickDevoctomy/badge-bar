using System.Windows.Media;
using System.Windows.Media.Imaging;
using BadgeBar.Core.Icons;
using BadgeBar.Icons;

namespace BadgeBar.UnitTests.Icons;

public sealed class IconImageFactoryTests
{
    [Fact]
    public void GivenIconPixels_WhenCreatingAnImage_ThenItIsAFrozenPremultipliedBitmap()
    {
        // Arrange
        var pixels = new byte[4 * 2 * 4];
        pixels[3] = 0xFF;
        var factory = new IconImageFactory();

        // Act
        var image = factory.Create(new IconBitmap(4, 2, pixels));

        // Assert
        var bitmap = Assert.IsAssignableFrom<BitmapSource>(image);
        Assert.True(bitmap.IsFrozen);
        Assert.Equal(4, bitmap.PixelWidth);
        Assert.Equal(2, bitmap.PixelHeight);
        Assert.Equal(PixelFormats.Pbgra32, bitmap.Format);
    }

    [Fact]
    public void GivenNoBitmap_WhenCreatingAnImage_ThenThrows()
    {
        // Arrange
        var factory = new IconImageFactory();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => factory.Create(null!));
    }
}
