namespace BadgeBar.Core.Settings;

/// <summary>
/// Settings that control how the bar looks and animates.
/// </summary>
public sealed class AppearanceSettings
{
    /// <summary>Gets or sets which side of the screen the bar sits on.</summary>
    public BarPosition BarPosition { get; set; } = BarPosition.SameAsTaskbar;

    /// <summary>Gets or sets the icon size in device-independent pixels.</summary>
    public int IconSize { get; set; } = 32;

    /// <summary>Gets or sets the gap between the bar and the screen edge, in device-independent pixels.</summary>
    public int EdgeMargin { get; set; } = 6;

    /// <summary>Gets or sets an extra horizontal offset in device-independent pixels.</summary>
    public int OffsetX { get; set; }

    /// <summary>Gets or sets an extra vertical offset in device-independent pixels.</summary>
    public int OffsetY { get; set; }

    /// <summary>Gets or sets the bar background colour (<c>#AARRGGBB</c> or <c>#RRGGBB</c>).</summary>
    public string BackgroundColor { get; set; } = "#B0101014";

    /// <summary>Gets or sets the colour of the breathing glow behind each icon.</summary>
    public string GlowColor { get; set; } = "#4FA3FF";

    /// <summary>Gets or sets the glow opacity at the bottom of each breath (0 to 1).</summary>
    public double GlowMinOpacity { get; set; } = 0.3;

    /// <summary>Gets or sets the glow opacity at the top of each breath (0 to 1).</summary>
    public double GlowMaxOpacity { get; set; } = 0.7;

    /// <summary>Gets or sets the length of one breath in seconds.</summary>
    public double BreathingPeriodSeconds { get; set; } = 4;

    /// <summary>Gets or sets the colour of the count bubble.</summary>
    public string BadgeColor { get; set; } = "#C42B1C";

    /// <summary>Gets or sets how many seconds without a badge change before the bar dims; 0 disables dimming.</summary>
    public double DimAfterSeconds { get; set; } = 30;

    /// <summary>Gets or sets the bar opacity while dimmed (0 to 1).</summary>
    public double DimmedOpacity { get; set; } = 0.4;

    /// <summary>Gets or sets the largest pixel-shift drift in physical pixels; 0 disables pixel shift.</summary>
    public int PixelShiftAmount { get; set; } = 3;

    /// <summary>Gets or sets how long one full pixel-shift cycle takes, in minutes.</summary>
    public double PixelShiftPeriodMinutes { get; set; } = 6;

    /// <summary>Gets or sets how often, in seconds, the pixel-shift position is updated.</summary>
    public double PixelShiftStepSeconds { get; set; } = 10;

    /// <summary>Gets or sets the frame-rate cap for all animations. Applied at start-up.</summary>
    public int AnimationFrameRate { get; set; } = 30;

    /// <summary>Gets or sets a value indicating whether badges without a number are shown as a dot.</summary>
    public bool ShowCountlessBadges { get; set; } = true;
}
