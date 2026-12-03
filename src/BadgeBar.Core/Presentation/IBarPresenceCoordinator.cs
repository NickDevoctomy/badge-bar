using BadgeBar.Core.Threading;

namespace BadgeBar.Core.Presentation;

/// <summary>
/// Decides whether the bar should be shown, and on which edge.
/// </summary>
public interface IBarPresenceCoordinator
{
    /// <summary>Raised on the UI thread when <see cref="Current"/> changes.</summary>
    event EventHandler<ValueChangedEventArgs<BarPresence>>? PresenceChanged;

    /// <summary>Gets the current decision.</summary>
    BarPresence Current { get; }
}
