using System.Text.Json.Nodes;

namespace BadgeBar.Core.Settings;

/// <summary>
/// One value to write into <c>settings.json</c>.
/// </summary>
/// <param name="Section">The top-level section, for example <c>Behavior</c>.</param>
/// <param name="Name">The setting's name within the section.</param>
/// <param name="Value">The JSON value to write.</param>
public sealed record SettingValue(string Section, string Name, JsonNode? Value);
