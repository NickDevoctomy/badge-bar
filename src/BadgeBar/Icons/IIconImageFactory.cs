using System.Windows.Media;
using BadgeBar.Core.Icons;

namespace BadgeBar.Icons;

/// <summary>
/// Converts raw icon pixels into WPF images.
/// </summary>
public interface IIconImageFactory
{
    /// <summary>Creates a frozen, thread-safe image from icon pixels.</summary>
    /// <param name="bitmap">The icon pixels.</param>
    /// <returns>The image.</returns>
    ImageSource Create(IconBitmap bitmap);
}
