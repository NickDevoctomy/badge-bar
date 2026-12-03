namespace BadgeBar.Core.Badges;

/// <summary>
/// Provides the app buttons currently on the primary taskbar.
/// </summary>
public interface ITaskbarButtonSource
{
    /// <summary>Reads the taskbar's app buttons.</summary>
    /// <returns>The buttons, or an empty list if the taskbar cannot be found.</returns>
    IReadOnlyList<TaskbarButton> GetButtons();
}
