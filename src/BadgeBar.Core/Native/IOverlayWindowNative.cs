using BadgeBar.Core.Geometry;

namespace BadgeBar.Core.Native;

/// <summary>
/// Win32 operations on the bar's own window.
/// </summary>
public interface IOverlayWindowNative
{
    /// <summary>
    /// Makes the window a no-activate tool window, so it never takes focus and never appears in Alt+Tab.
    /// </summary>
    /// <param name="window">The window handle.</param>
    void ApplyOverlayStyles(nint window);

    /// <summary>Moves the window without resizing, activating or changing its z-order.</summary>
    /// <param name="window">The window handle.</param>
    /// <param name="topLeft">The new top-left corner in physical pixels.</param>
    void MoveTo(nint window, PixelPoint topLeft);
}
