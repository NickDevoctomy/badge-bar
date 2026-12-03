using BadgeBar.Core.Geometry;

namespace BadgeBar.Core.Taskbar;

/// <summary>
/// Where the taskbar is docked.
/// </summary>
/// <param name="Edge">The monitor edge the taskbar is docked to.</param>
/// <param name="MonitorBounds">The bounds of the taskbar's monitor, in physical pixels.</param>
/// <param name="Thickness">How far the taskbar reaches into the screen when shown, in physical pixels.</param>
public sealed record TaskbarPlacement(ScreenEdge Edge, PixelRect MonitorBounds, int Thickness);
