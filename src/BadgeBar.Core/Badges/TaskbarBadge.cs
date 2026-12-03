namespace BadgeBar.Core.Badges;

/// <summary>
/// An app that currently has a badge on the taskbar.
/// </summary>
/// <param name="AppId">The app's ID (AppUserModelID or executable path).</param>
/// <param name="AppName">The app's display name.</param>
/// <param name="Count">The unread count, or <see langword="null"/> for a badge without a number.</param>
/// <param name="Description">The text the badge was read from.</param>
public sealed record TaskbarBadge(string AppId, string AppName, int? Count, string Description);
