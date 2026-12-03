using BadgeBar.Core.Geometry;
using BadgeBar.Core.Taskbar;

namespace BadgeBar.Core.Presentation;

/// <summary>
/// Works out where the bar window goes.
/// </summary>
public interface IBarLayoutCalculator
{
    /// <summary>Calculates the bar window's top-left corner.</summary>
    /// <param name="barEdge">The screen edge the bar sits on.</param>
    /// <param name="taskbar">The taskbar's state, which gives the monitor and whether the taskbar is in the way.</param>
    /// <param name="windowSize">The bar window's size in physical pixels.</param>
    /// <param name="dpiScale">Physical pixels per device-independent pixel on the bar's monitor.</param>
    /// <param name="windowPadding">Transparent padding inside the window around the visible bar, in device-independent pixels.</param>
    /// <returns>The top-left corner in physical screen pixels.</returns>
    PixelPoint Calculate(ScreenEdge barEdge, TaskbarState taskbar, PixelSize windowSize, double dpiScale, double windowPadding);
}
