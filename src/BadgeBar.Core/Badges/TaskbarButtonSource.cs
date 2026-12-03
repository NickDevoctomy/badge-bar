using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Badges;

/// <summary>
/// Finds the taskbar's button host window and reads its buttons through UI Automation.
/// </summary>
/// <remarks>
/// On Windows 11 the XAML button tree is missing from the normal UI Automation view while an
/// auto-hidden taskbar is hidden. Starting from the host window's handle still exposes it, so
/// the host window is located with Win32 first.
/// </remarks>
public sealed class TaskbarButtonSource : ITaskbarButtonSource
{
    private readonly IWindowInspector _windows;
    private readonly ITaskbarAutomation _automation;
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskbarButtonSource"/> class.
    /// </summary>
    /// <param name="windows">Win32 window queries.</param>
    /// <param name="automation">UI Automation access.</param>
    /// <param name="settings">The current settings.</param>
    public TaskbarButtonSource(IWindowInspector windows, ITaskbarAutomation automation, IOptionsMonitor<BadgeBarSettings> settings)
    {
        _windows = windows;
        _automation = automation;
        _settings = settings;
    }

    /// <inheritdoc />
    public IReadOnlyList<TaskbarButton> GetButtons()
    {
        var detection = _settings.CurrentValue.Detection;
        var taskbar = _windows.FindTopLevelWindow(detection.TaskbarWindowClassName);
        if (taskbar == 0)
        {
            return [];
        }

        foreach (var host in detection.TaskbarHosts)
        {
            var hostWindow = _windows.FindDescendantWindow(taskbar, host.WindowClassName);
            if (hostWindow == 0)
            {
                continue;
            }

            var buttons = _automation.FindButtons(hostWindow, host.ButtonClassName);
            if (buttons.Count > 0)
            {
                return buttons;
            }
        }

        return [];
    }
}
