namespace BadgeBar.Core.Settings;

/// <summary>
/// Locations of Badge Bar's files on disk.
/// </summary>
public interface IAppPaths
{
    /// <summary>Gets the folder that holds settings and logs.</summary>
    string DataDirectory { get; }

    /// <summary>Gets the full path of <c>settings.json</c>.</summary>
    string SettingsFile { get; }

    /// <summary>Gets the folder that log files are written to.</summary>
    string LogDirectory { get; }
}
