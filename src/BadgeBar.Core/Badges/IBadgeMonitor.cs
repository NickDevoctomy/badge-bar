using BadgeBar.Core.Threading;

namespace BadgeBar.Core.Badges;

/// <summary>
/// Keeps track of which apps have taskbar badges.
/// </summary>
public interface IBadgeMonitor
{
    /// <summary>Raised on the UI thread when the set of badges changes.</summary>
    event EventHandler<ValueChangedEventArgs<IReadOnlyList<TaskbarBadge>>>? BadgesChanged;

    /// <summary>Gets the most recent badges.</summary>
    IReadOnlyList<TaskbarBadge> Current { get; }
}
