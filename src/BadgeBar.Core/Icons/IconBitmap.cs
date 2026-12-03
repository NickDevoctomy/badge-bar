namespace BadgeBar.Core.Icons;

/// <summary>
/// A 32-bit premultiplied BGRA image, top-down.
/// </summary>
/// <param name="Width">The width in pixels.</param>
/// <param name="Height">The height in pixels.</param>
/// <param name="Pixels">The pixel data, <c>Width * 4</c> bytes per row.</param>
public sealed record IconBitmap(int Width, int Height, ReadOnlyMemory<byte> Pixels)
{
    /// <summary>Gets the number of bytes per row.</summary>
    public int Stride => Width * 4;
}
