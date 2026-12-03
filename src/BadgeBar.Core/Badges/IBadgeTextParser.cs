namespace BadgeBar.Core.Badges;

/// <summary>
/// Extracts the app name and badge from a taskbar button's text.
/// </summary>
public interface IBadgeTextParser
{
    /// <summary>Parses a button's name and overlay description.</summary>
    /// <param name="name">The button's accessible name.</param>
    /// <param name="overlayDescription">The overlay icon description, if any.</param>
    /// <returns>The app name and badge.</returns>
    ButtonReading Parse(string name, string? overlayDescription);
}
