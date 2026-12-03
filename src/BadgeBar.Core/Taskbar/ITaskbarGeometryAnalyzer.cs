using BadgeBar.Core.Geometry;

namespace BadgeBar.Core.Taskbar;

/// <summary>
/// Works out the taskbar's state from its position.
/// </summary>
public interface ITaskbarGeometryAnalyzer
{
    /// <summary>Analyses the taskbar's bounds.</summary>
    /// <param name="taskbar">The taskbar window bounds.</param>
    /// <param name="monitor">The bounds of the taskbar's monitor.</param>
    /// <param name="hiddenThreshold">How many pixels may remain on screen while still counting as hidden.</param>
    /// <returns>The taskbar state.</returns>
    TaskbarState Analyze(PixelRect taskbar, PixelRect monitor, int hiddenThreshold);
}
