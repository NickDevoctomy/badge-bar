using BadgeBar.Core.Geometry;

namespace BadgeBar.Core.Native;

/// <summary>
/// Read-only queries about top-level and child windows.
/// </summary>
public interface IWindowInspector
{
    /// <summary>Finds the first top-level window with the given class name.</summary>
    /// <param name="className">The Win32 window class name.</param>
    /// <returns>The window handle, or zero if none exists.</returns>
    nint FindTopLevelWindow(string className);

    /// <summary>Finds the first descendant window of <paramref name="parent"/> with the given class name.</summary>
    /// <param name="parent">The parent window.</param>
    /// <param name="className">The Win32 window class name.</param>
    /// <returns>The window handle, or zero if none exists.</returns>
    nint FindDescendantWindow(nint parent, string className);

    /// <summary>Gets a window's bounds in physical screen pixels.</summary>
    /// <param name="window">The window handle.</param>
    /// <returns>The bounds, or <see langword="null"/> if the window no longer exists.</returns>
    PixelRect? GetWindowBounds(nint window);

    /// <summary>Gets the bounds of the monitor that a window is mostly on.</summary>
    /// <param name="window">The window handle.</param>
    /// <returns>The monitor bounds, or <see langword="null"/> if they cannot be read.</returns>
    PixelRect? GetMonitorBounds(nint window);

    /// <summary>Gets the ID of the process that owns a window.</summary>
    /// <param name="window">The window handle.</param>
    /// <returns>The process ID, or zero if the window no longer exists.</returns>
    int GetProcessId(nint window);

    /// <summary>Gets the window the user is currently working in.</summary>
    /// <returns>The window handle, or zero if there is none.</returns>
    nint GetForegroundWindow();

    /// <summary>Gets a window's Win32 class name.</summary>
    /// <param name="window">The window handle.</param>
    /// <returns>The class name, or an empty string if it cannot be read.</returns>
    string GetClassName(nint window);

    /// <summary>Determines whether a window is maximised.</summary>
    /// <param name="window">The window handle.</param>
    /// <returns><see langword="true"/> if the window is maximised.</returns>
    bool IsMaximized(nint window);
}
