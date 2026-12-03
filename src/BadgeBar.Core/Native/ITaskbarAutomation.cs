using BadgeBar.Core.Badges;

namespace BadgeBar.Core.Native;

/// <summary>
/// Reads taskbar app buttons through UI Automation.
/// </summary>
public interface ITaskbarAutomation
{
    /// <summary>
    /// Finds app buttons in the UI Automation subtree of a host window.
    /// </summary>
    /// <param name="hostWindow">The window that hosts the buttons.</param>
    /// <param name="buttonClassName">The buttons' UI Automation class name, or <see langword="null"/> for any Button.</param>
    /// <returns>The buttons found, in taskbar order.</returns>
    IReadOnlyList<TaskbarButton> FindButtons(nint hostWindow, string? buttonClassName);
}
