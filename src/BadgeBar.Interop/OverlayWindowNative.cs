using System.Diagnostics.CodeAnalysis;
using BadgeBar.Core.Geometry;
using BadgeBar.Core.Native;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IOverlayWindowNative"/> over user32.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Thin Win32 adapter; behaviour is exercised by running the app.")]
public sealed class OverlayWindowNative : IOverlayWindowNative
{
    /// <inheritdoc />
    public void ApplyOverlayStyles(nint window)
    {
        var style = (long)NativeMethods.GetWindowLongPtr(window, NativeMethods.GwlExStyle);
        style |= NativeMethods.WsExToolWindow | NativeMethods.WsExNoActivate;
        style &= ~NativeMethods.WsExAppWindow;
        NativeMethods.SetWindowLongPtr(window, NativeMethods.GwlExStyle, (nint)style);
    }

    /// <inheritdoc />
    public void MoveTo(nint window, PixelPoint topLeft) =>
        NativeMethods.SetWindowPos(
            window,
            0,
            topLeft.X,
            topLeft.Y,
            0,
            0,
            NativeMethods.SwpNoSize | NativeMethods.SwpNoZOrder | NativeMethods.SwpNoActivate);
}
