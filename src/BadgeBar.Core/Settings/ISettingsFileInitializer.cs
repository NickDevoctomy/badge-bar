namespace BadgeBar.Core.Settings;

/// <summary>
/// Makes sure a settings file exists so there is something for the user to edit.
/// </summary>
public interface ISettingsFileInitializer
{
    /// <summary>
    /// Creates the data folder and writes a default <c>settings.json</c> if one does not exist yet.
    /// </summary>
    /// <returns><see langword="true"/> if a new file was written.</returns>
    bool EnsureSettingsFile();
}
