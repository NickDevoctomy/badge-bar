namespace BadgeBar.Core.Geometry;

/// <summary>
/// A point (or offset) in physical screen pixels.
/// </summary>
/// <param name="X">The horizontal coordinate.</param>
/// <param name="Y">The vertical coordinate.</param>
public readonly record struct PixelPoint(int X, int Y);
