namespace BadgeBar.Core.Taskbar;

/// <summary>
/// Whether the taskbar is on screen, and where it is docked.
/// </summary>
/// <param name="IsHidden">Whether the (auto-hidden) taskbar has slid off screen.</param>
/// <param name="Placement">Where the taskbar is docked.</param>
public sealed record TaskbarState(bool IsHidden, TaskbarPlacement Placement);
