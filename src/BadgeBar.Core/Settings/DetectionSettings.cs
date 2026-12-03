namespace BadgeBar.Core.Settings;

/// <summary>
/// Settings that control how taskbar buttons are found and how badge text is parsed.
/// </summary>
public sealed class DetectionSettings
{
    /// <summary>Gets or sets how often, in milliseconds, the taskbar is scanned for badges.</summary>
    public int PollingIntervalMilliseconds { get; set; } = 1000;

    /// <summary>Gets or sets the UI Automation connection and transaction timeout in milliseconds.</summary>
    public int AutomationTimeoutMilliseconds { get; set; } = 2000;

    /// <summary>Gets or sets the window class of the primary taskbar.</summary>
    public string TaskbarWindowClassName { get; set; } = "Shell_TrayWnd";

    /// <summary>
    /// Gets or sets the windows inside the taskbar that host app buttons, tried in order.
    /// Empty means the built-in defaults (Windows 11 XAML taskbar, then the Windows 10 task list).
    /// </summary>
    public TaskbarHostSettings[] TaskbarHosts { get; set; } = [];

    /// <summary>
    /// Gets or sets the regular expressions that recognise badge text, tried in order.
    /// A named group <c>count</c> captures the number; a match without it is shown as a dot.
    /// Empty means the built-in English defaults.
    /// </summary>
    public string[] BadgePatterns { get; set; } = [];

    /// <summary>Gets or sets the text that separates the app name from status text in a button name.</summary>
    public string NameSeparator { get; set; } = " - ";

    /// <summary>
    /// Gets or sets suffixes stripped from button names (for example <c>" pinned"</c>).
    /// Empty means the built-in defaults.
    /// </summary>
    public string[] IgnoredNameSuffixes { get; set; } = [];

    /// <summary>Gets or sets the prefix Windows puts in front of the app ID in a button's automation ID.</summary>
    public string AppIdPrefix { get; set; } = "Appid: ";

    /// <summary>
    /// Gets or sets a value indicating whether an overlay icon description that matches no pattern
    /// still counts as a badge (shown as a dot).
    /// </summary>
    public bool TreatUnmatchedOverlayAsBadge { get; set; }

    /// <summary>Gets or sets app names or IDs to show; empty shows every app.</summary>
    public string[] AllowList { get; set; } = [];

    /// <summary>Gets or sets app names or IDs that are never shown. Takes priority over <see cref="AllowList"/>.</summary>
    public string[] DenyList { get; set; } = [];
}
