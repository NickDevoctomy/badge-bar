namespace BadgeBar.Core.Badges;

/// <summary>
/// A snapshot of one app button on the taskbar.
/// </summary>
/// <param name="Name">The button's accessible name, for example <c>"Signal - 1 running window pinned"</c>.</param>
/// <param name="AutomationId">The button's automation ID, which carries the app ID on Windows 11.</param>
/// <param name="OverlayDescription">The overlay icon's description (UI Automation help text), if any.</param>
public sealed record TaskbarButton(string Name, string AutomationId, string? OverlayDescription);
