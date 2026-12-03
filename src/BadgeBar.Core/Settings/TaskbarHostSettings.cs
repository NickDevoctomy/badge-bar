namespace BadgeBar.Core.Settings;

/// <summary>
/// Describes a window inside the taskbar whose UI Automation subtree contains app buttons.
/// </summary>
public sealed class TaskbarHostSettings
{
    /// <summary>Gets or sets the Win32 class name of the host window.</summary>
    public string WindowClassName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UI Automation class name of the app buttons, or <see langword="null"/>
    /// to accept any element whose control type is Button.
    /// </summary>
    public string? ButtonClassName { get; set; }
}
