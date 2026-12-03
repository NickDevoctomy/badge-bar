namespace BadgeBar.Core.Badges;

/// <summary>
/// A badge found on a taskbar button.
/// </summary>
/// <param name="Count">The unread count, or <see langword="null"/> when the badge has no number (shown as a dot).</param>
/// <param name="Description">The text the badge was read from.</param>
public sealed record BadgeInfo(int? Count, string Description);
