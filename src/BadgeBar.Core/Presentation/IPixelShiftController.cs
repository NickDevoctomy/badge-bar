using BadgeBar.Core.Geometry;
using BadgeBar.Core.Threading;

namespace BadgeBar.Core.Presentation;

/// <summary>
/// Slowly drifts the bar by a few pixels so no pixel stays lit in one place.
/// </summary>
public interface IPixelShiftController
{
    /// <summary>Raised on the UI thread when <see cref="Offset"/> changes.</summary>
    event EventHandler<ValueChangedEventArgs<PixelPoint>>? Changed;

    /// <summary>Gets the current drift in physical pixels.</summary>
    PixelPoint Offset { get; }
}
