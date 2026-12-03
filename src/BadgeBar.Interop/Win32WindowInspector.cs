using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using BadgeBar.Core.Geometry;
using BadgeBar.Core.Native;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IWindowInspector"/> over user32.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Thin Win32 adapter; behaviour is exercised by running the app.")]
public sealed class Win32WindowInspector : IWindowInspector
{
    private const int ClassNameCapacity = 256;

    /// <inheritdoc />
    public nint FindTopLevelWindow(string className) => NativeMethods.FindWindow(className, null);

    /// <inheritdoc />
    public nint FindDescendantWindow(nint parent, string className)
    {
        nint found = 0;
        NativeMethods.EnumChildWindows(
            parent,
            (window, _) =>
            {
                if (!string.Equals(GetClassName(window), className, StringComparison.Ordinal))
                {
                    return true;
                }

                found = window;
                return false;
            },
            0);
        return found;
    }

    /// <inheritdoc />
    public PixelRect? GetWindowBounds(nint window) =>
        NativeMethods.GetWindowRect(window, out var rect) ? ToPixelRect(rect) : null;

    /// <inheritdoc />
    public PixelRect? GetMonitorBounds(nint window)
    {
        var monitor = NativeMethods.MonitorFromWindow(window, NativeMethods.MonitorDefaultToNearest);
        var info = new NativeMethods.MonitorInfo { CbSize = Marshal.SizeOf<NativeMethods.MonitorInfo>() };
        return monitor != 0 && NativeMethods.GetMonitorInfo(monitor, ref info) ? ToPixelRect(info.RcMonitor) : null;
    }

    /// <inheritdoc />
    public int GetProcessId(nint window)
    {
        var threadId = NativeMethods.GetWindowThreadProcessId(window, out var processId);
        return threadId == 0 ? 0 : (int)processId;
    }

    /// <inheritdoc />
    public nint GetForegroundWindow() => NativeMethods.GetForegroundWindow();

    /// <inheritdoc />
    public string GetClassName(nint window)
    {
        var buffer = new char[ClassNameCapacity];
        var length = NativeMethods.GetClassName(window, buffer, buffer.Length);
        return length > 0 ? new string(buffer, 0, length) : string.Empty;
    }

    /// <inheritdoc />
    public bool IsMaximized(nint window) => NativeMethods.IsZoomed(window);

    private static PixelRect ToPixelRect(NativeMethods.Rect rect) => new(rect.Left, rect.Top, rect.Right, rect.Bottom);
}
