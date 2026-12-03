namespace BadgeBar.Core.Settings;

/// <summary>
/// Changes individual values in <c>settings.json</c>.
/// </summary>
public interface ISettingsWriter
{
    /// <summary>
    /// Writes values into the settings file, keeping everything else in it as it was. The running app picks the
    /// change up through its settings reload.
    /// </summary>
    /// <param name="values">The values to write.</param>
    /// <exception cref="InvalidDataException">The existing file is not a JSON object, so it is left alone.</exception>
    void Write(IEnumerable<SettingValue> values);
}
