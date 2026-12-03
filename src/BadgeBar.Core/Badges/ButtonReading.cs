namespace BadgeBar.Core.Badges;

/// <summary>
/// The result of parsing a taskbar button's text.
/// </summary>
/// <param name="AppName">The app's display name.</param>
/// <param name="Badge">The badge, or <see langword="null"/> if the button has none.</param>
public sealed record ButtonReading(string AppName, BadgeInfo? Badge);
