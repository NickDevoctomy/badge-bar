namespace BadgeBar.Core.Badges;

/// <summary>
/// Reads the badges currently on the taskbar.
/// </summary>
public interface IBadgeScanner
{
    /// <summary>Scans the taskbar once. May be slow; call it off the UI thread.</summary>
    /// <returns>The badged apps, in taskbar order.</returns>
    IReadOnlyList<TaskbarBadge> Scan();
}
