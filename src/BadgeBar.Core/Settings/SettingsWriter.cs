using System.IO.Abstractions;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BadgeBar.Core.Settings;

/// <summary>
/// Edits <c>settings.json</c> as a JSON document, so values it doesn't touch (and their order) survive.
/// </summary>
/// <remarks>
/// Section and setting names are matched ignoring case, as configuration binding does, so a hand-edited
/// <c>"behavior"</c> section is updated rather than duplicated.
/// </remarks>
public sealed class SettingsWriter : ISettingsWriter
{
    private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };
    private static readonly JsonDocumentOptions ReadOptions = new()
    {
        AllowTrailingCommas = true,
        CommentHandling = JsonCommentHandling.Skip,
    };

    private readonly IFileSystem _fileSystem;
    private readonly IAppPaths _paths;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsWriter"/> class.
    /// </summary>
    /// <param name="fileSystem">The file system.</param>
    /// <param name="paths">Where the settings file lives.</param>
    public SettingsWriter(IFileSystem fileSystem, IAppPaths paths)
    {
        _fileSystem = fileSystem;
        _paths = paths;
    }

    /// <inheritdoc />
    public void Write(IEnumerable<SettingValue> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        var root = Read();
        foreach (var value in values)
        {
            var section = GetOrAddSection(root, value.Section);
            section[FindKey(section, value.Name) ?? value.Name] = value.Value?.DeepClone();
        }

        _fileSystem.Directory.CreateDirectory(_paths.DataDirectory);
        _fileSystem.File.WriteAllText(_paths.SettingsFile, root.ToJsonString(WriteOptions));
    }

    private static JsonObject GetOrAddSection(JsonObject root, string name)
    {
        var key = FindKey(root, name);
        if (key is not null && root[key] is JsonObject existing)
        {
            return existing;
        }

        var section = new JsonObject();
        root[key ?? name] = section;
        return section;
    }

    private static string? FindKey(JsonObject node, string name) =>
        node.Select(p => p.Key).FirstOrDefault(k => string.Equals(k, name, StringComparison.OrdinalIgnoreCase));

    private JsonObject Read()
    {
        if (!_fileSystem.File.Exists(_paths.SettingsFile))
        {
            return [];
        }

        var text = _fileSystem.File.ReadAllText(_paths.SettingsFile);
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        try
        {
            return JsonNode.Parse(text, documentOptions: ReadOptions) as JsonObject
                ?? throw new InvalidDataException($"{_paths.SettingsFile} does not contain a JSON object.");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"{_paths.SettingsFile} is not valid JSON: {ex.Message}", ex);
        }
    }
}
