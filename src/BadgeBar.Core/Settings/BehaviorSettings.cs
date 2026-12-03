namespace BadgeBar.Core.Settings;

/// <summary>
/// Settings that control when the bar appears and how the app integrates with Windows.
/// </summary>
public sealed class BehaviorSettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the bar hides while the taskbar is on screen. When <see langword="false"/>
    /// the bar stays up and moves clear of the taskbar if they share an edge.
    /// </summary>
    public bool HideWhenTaskbarShown { get; set; } = true;

    /// <summary>
    /// Gets or sets how many pixels of the taskbar may remain on screen while it still counts as hidden.
    /// An auto-hidden taskbar normally leaves a 2 px strip.
    /// </summary>
    public int HiddenTaskbarThreshold { get; set; } = 4;

    /// <summary>Gets or sets how long the taskbar must stay hidden before the bar appears, in milliseconds.</summary>
    public int TaskbarDebounceMilliseconds { get; set; } = 50;

    /// <summary>Gets or sets how often the taskbar position is re-checked as a fallback to window events, in milliseconds.</summary>
    public int TaskbarFallbackPollMilliseconds { get; set; } = 1000;

    /// <summary>Gets or sets a value indicating whether the bar hides while a full-screen app is in front.</summary>
    public bool HideWhenFullscreen { get; set; } = true;

    /// <summary>Gets or sets how often full-screen state is checked, in milliseconds.</summary>
    public int FullscreenPollMilliseconds { get; set; } = 1000;

    /// <summary>Gets or sets a value indicating whether a notification-area icon is shown.</summary>
    public bool ShowTrayIcon { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether Badge Bar starts when you sign in to Windows.</summary>
    public bool LaunchAtLogin { get; set; } = true;

    /// <summary>Gets or sets the minimum log level written to the log file (for example Information or Debug).</summary>
    public string LogLevel { get; set; } = "Information";
}
