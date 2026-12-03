namespace BadgeBar.Core.Settings;

/// <summary>
/// Root of the user-editable <c>settings.json</c> file.
/// </summary>
public sealed class BadgeBarSettings
{
    /// <summary>Gets or sets how badges are read from the taskbar.</summary>
    public DetectionSettings Detection { get; set; } = new();

    /// <summary>Gets or sets how the bar looks and animates.</summary>
    public AppearanceSettings Appearance { get; set; } = new();

    /// <summary>Gets or sets when the bar is shown and how the app integrates with Windows.</summary>
    public BehaviorSettings Behavior { get; set; } = new();
}
