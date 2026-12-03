using System.Windows.Media;
using System.Windows.Media.Imaging;
using BadgeBar.Core.Icons;

namespace BadgeBar.Icons;

/// <summary>
/// Default <see cref="IIconImageFactory"/>, producing premultiplied-alpha bitmaps.
/// </summary>
public sealed class IconImageFactory : IIconImageFactory
{
    private const double Dpi = 96;

    /// <inheritdoc />
    public ImageSource Create(IconBitmap bitmap)
    {
        ArgumentNullException.ThrowIfNull(bitmap);

        var image = BitmapSource.Create(
            bitmap.Width,
            bitmap.Height,
            Dpi,
            Dpi,
            PixelFormats.Pbgra32,
            null,
            bitmap.Pixels.ToArray(),
            bitmap.Stride);
        image.Freeze();
        return image;
    }
}
