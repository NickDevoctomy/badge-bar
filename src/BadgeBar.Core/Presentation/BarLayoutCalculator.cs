using BadgeBar.Core.Geometry;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Taskbar;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Presentation;

/// <summary>
/// Centres the bar along its screen edge, just inside the screen, then applies the user offset and pixel shift.
/// </summary>
/// <remarks>
/// The edge margin is measured to the visible bar, so the window's transparent padding is subtracted from it.
/// When the taskbar is on screen along the same edge, the bar sits beyond it rather than on top of it.
/// </remarks>
public sealed class BarLayoutCalculator : IBarLayoutCalculator
{
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly IPixelShiftController _pixelShift;

    /// <summary>
    /// Initializes a new instance of the <see cref="BarLayoutCalculator"/> class.
    /// </summary>
    /// <param name="settings">The current settings.</param>
    /// <param name="pixelShift">The pixel-shift controller.</param>
    public BarLayoutCalculator(IOptionsMonitor<BadgeBarSettings> settings, IPixelShiftController pixelShift)
    {
        _settings = settings;
        _pixelShift = pixelShift;
    }

    /// <inheritdoc />
    public PixelPoint Calculate(ScreenEdge barEdge, TaskbarState taskbar, PixelSize windowSize, double dpiScale, double windowPadding)
    {
        ArgumentNullException.ThrowIfNull(taskbar);

        var appearance = _settings.CurrentValue.Appearance;
        var placement = taskbar.Placement;
        var taskbarInTheWay = !taskbar.IsHidden && placement.Edge == barEdge;
        var margin = ToPixels(appearance.EdgeMargin - windowPadding) + (taskbarInTheWay ? placement.Thickness : 0);
        var monitor = placement.MonitorBounds;
        var centredX = monitor.Left + ((monitor.Width - windowSize.Width) / 2);
        var centredY = monitor.Top + ((monitor.Height - windowSize.Height) / 2);

        var (x, y) = barEdge switch
        {
            ScreenEdge.Top => (centredX, monitor.Top + margin),
            ScreenEdge.Left => (monitor.Left + margin, centredY),
            ScreenEdge.Right => (monitor.Right - margin - windowSize.Width, centredY),
            _ => (centredX, monitor.Bottom - margin - windowSize.Height),
        };

        var shift = _pixelShift.Offset;
        return new PixelPoint(
            x + ToPixels(appearance.OffsetX) + shift.X,
            y + ToPixels(appearance.OffsetY) + shift.Y);

        int ToPixels(double deviceIndependentPixels) => (int)Math.Round(deviceIndependentPixels * dpiScale);
    }
}
