using BadgeBar.Core.Native;

namespace BadgeBar.Core.Fullscreen;

/// <summary>
/// Combines Windows' notification state with a check that the foreground window covers its whole monitor.
/// </summary>
/// <remarks>
/// Maximised windows are excluded: with an auto-hidden taskbar they cover the whole monitor too,
/// but they are not full-screen.
/// </remarks>
public sealed class FullscreenDetector : IFullscreenDetector
{
    private static readonly HashSet<string> ShellWindowClasses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Progman",
        "WorkerW",
        "Shell_TrayWnd",
        "Shell_SecondaryTrayWnd",
    };

    private readonly IUserNotificationState _notificationState;
    private readonly IWindowInspector _windows;

    /// <summary>
    /// Initializes a new instance of the <see cref="FullscreenDetector"/> class.
    /// </summary>
    /// <param name="notificationState">Windows' notification state.</param>
    /// <param name="windows">Win32 window queries.</param>
    public FullscreenDetector(IUserNotificationState notificationState, IWindowInspector windows)
    {
        _notificationState = notificationState;
        _windows = windows;
    }

    /// <inheritdoc />
    public bool IsFullscreenActive()
    {
        if (_notificationState.IsFullscreenOrBusy())
        {
            return true;
        }

        var foreground = _windows.GetForegroundWindow();
        if (foreground == 0
            || ShellWindowClasses.Contains(_windows.GetClassName(foreground))
            || _windows.IsMaximized(foreground))
        {
            return false;
        }

        var bounds = _windows.GetWindowBounds(foreground);
        var monitor = _windows.GetMonitorBounds(foreground);
        return bounds is { } window && monitor is { } screen && window.Covers(screen);
    }
}
