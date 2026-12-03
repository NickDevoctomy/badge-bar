namespace BadgeBar.Core.Geometry;

/// <summary>
/// A rectangle in physical screen pixels, using Win32 conventions (right and bottom are exclusive).
/// </summary>
/// <param name="Left">The left edge.</param>
/// <param name="Top">The top edge.</param>
/// <param name="Right">The right edge (exclusive).</param>
/// <param name="Bottom">The bottom edge (exclusive).</param>
public readonly record struct PixelRect(int Left, int Top, int Right, int Bottom)
{
    /// <summary>Gets the width of the rectangle.</summary>
    public int Width => Right - Left;

    /// <summary>Gets the height of the rectangle.</summary>
    public int Height => Bottom - Top;

    /// <summary>Gets a value indicating whether the rectangle has no area.</summary>
    public bool IsEmpty => Width <= 0 || Height <= 0;

    /// <summary>
    /// Returns the overlapping area of this rectangle and <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The rectangle to intersect with.</param>
    /// <returns>The intersection, or the default (empty) rectangle when they do not overlap.</returns>
    public PixelRect Intersect(PixelRect other)
    {
        var result = new PixelRect(
            Math.Max(Left, other.Left),
            Math.Max(Top, other.Top),
            Math.Min(Right, other.Right),
            Math.Min(Bottom, other.Bottom));

        return result.IsEmpty ? default : result;
    }

    /// <summary>
    /// Determines whether this rectangle completely covers <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The rectangle that may be covered.</param>
    /// <returns><see langword="true"/> when every pixel of <paramref name="other"/> lies within this rectangle.</returns>
    public bool Covers(PixelRect other) =>
        Left <= other.Left && Top <= other.Top && Right >= other.Right && Bottom >= other.Bottom;
}
