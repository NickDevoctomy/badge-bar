using BadgeBar.Core.Badges;

namespace BadgeBar.ViewModels;

/// <summary>
/// Creates view models for newly badged apps.
/// </summary>
public interface IBadgeItemFactory
{
    /// <summary>Creates an item for a badge.</summary>
    /// <param name="badge">The badge.</param>
    /// <returns>The new item.</returns>
    BadgeItemViewModel Create(TaskbarBadge badge);
}
