using BadgeBar.Core.Geometry;
using BadgeBar.Core.Taskbar;

namespace BadgeBar.Core.Presentation;

/// <summary>
/// Whether the bar should be on screen, and where.
/// </summary>
/// <param name="IsVisible">Whether the bar should be shown.</param>
/// <param name="Edge">The screen edge the bar sits on.</param>
/// <param name="Taskbar">The taskbar's state, or <see langword="null"/> if it has not been found.</param>
public sealed record BarPresence(bool IsVisible, ScreenEdge Edge, TaskbarState? Taskbar);
