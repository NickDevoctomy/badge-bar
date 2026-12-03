namespace BadgeBar.Core.Settings;

/// <summary>
/// Default <see cref="IAppPaths"/> rooted at a single data folder.
/// </summary>
public sealed class AppPaths : IAppPaths
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppPaths"/> class.
    /// </summary>
    /// <param name="dataDirectory">The folder that holds settings and logs, normally <c>%AppData%\BadgeBar</c>.</param>
    public AppPaths(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        DataDirectory = dataDirectory;
        SettingsFile = Path.Combine(dataDirectory, "settings.json");
        LogDirectory = Path.Combine(dataDirectory, "logs");
    }

    /// <inheritdoc />
    public string DataDirectory { get; }

    /// <inheritdoc />
    public string SettingsFile { get; }

    /// <inheritdoc />
    public string LogDirectory { get; }
}
