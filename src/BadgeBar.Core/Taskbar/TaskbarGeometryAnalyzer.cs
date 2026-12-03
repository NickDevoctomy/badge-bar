using BadgeBar.Core.Geometry;

namespace BadgeBar.Core.Taskbar;

/// <summary>
/// Infers the docked edge from the taskbar's shape and position, and hidden state from how much of it is on screen.
/// </summary>
public sealed class TaskbarGeometryAnalyzer : ITaskbarGeometryAnalyzer
{
    /// <inheritdoc />
    public TaskbarState Analyze(PixelRect taskbar, PixelRect monitor, int hiddenThreshold)
    {
        var edge = GetEdge(taskbar, monitor);
        var visible = taskbar.Intersect(monitor);
        var isHorizontal = edge is ScreenEdge.Top or ScreenEdge.Bottom;
        var visibleThickness = isHorizontal ? visible.Height : visible.Width;
        var thickness = isHorizontal ? taskbar.Height : taskbar.Width;

        return new TaskbarState(visibleThickness <= hiddenThreshold, new TaskbarPlacement(edge, monitor, thickness));
    }

    private static ScreenEdge GetEdge(PixelRect taskbar, PixelRect monitor)
    {
        if (taskbar.Width >= taskbar.Height)
        {
            var taskbarMiddle = taskbar.Top + (taskbar.Height / 2);
            var monitorMiddle = monitor.Top + (monitor.Height / 2);
            return taskbarMiddle < monitorMiddle ? ScreenEdge.Top : ScreenEdge.Bottom;
        }

        var taskbarCentre = taskbar.Left + (taskbar.Width / 2);
        var monitorCentre = monitor.Left + (monitor.Width / 2);
        return taskbarCentre < monitorCentre ? ScreenEdge.Left : ScreenEdge.Right;
    }
}
