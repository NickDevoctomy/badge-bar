using System.IO.Abstractions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BadgeBar.Core.Settings;

/// <summary>
/// Writes a <c>settings.json</c> containing every default value on first run, so users can see what to change.
/// </summary>
public sealed class SettingsFileInitializer : ISettingsFileInitializer
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly IFileSystem _fileSystem;
    private readonly IAppPaths _paths;
    private readonly SettingsDefaults _defaults;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsFileInitializer"/> class.
    /// </summary>
    /// <param name="fileSystem">The file system.</param>
    /// <param name="paths">Where the settings file lives.</param>
    /// <param name="defaults">The default values to write.</param>
    public SettingsFileInitializer(IFileSystem fileSystem, IAppPaths paths, SettingsDefaults defaults)
    {
        _fileSystem = fileSystem;
        _paths = paths;
        _defaults = defaults;
    }

    /// <inheritdoc />
    public bool EnsureSettingsFile()
    {
        _fileSystem.Directory.CreateDirectory(_paths.DataDirectory);
        if (_fileSystem.File.Exists(_paths.SettingsFile))
        {
            return false;
        }

        var json = JsonSerializer.Serialize(_defaults.CreateDefaultSettings(), SerializerOptions);
        _fileSystem.File.WriteAllText(_paths.SettingsFile, json);
        return true;
    }
}
