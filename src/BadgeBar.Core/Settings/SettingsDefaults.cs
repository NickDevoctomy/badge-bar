using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Settings;

/// <summary>
/// Fills list-valued settings with built-in defaults when the user's file leaves them empty.
/// </summary>
/// <remarks>
/// Configuration binding appends to pre-populated collections rather than replacing them, so
/// list defaults are applied after binding instead of in property initialisers.
/// </remarks>
public sealed class SettingsDefaults : IPostConfigureOptions<BadgeBarSettings>
{
    /// <summary>Gets the built-in badge patterns (English).</summary>
    public IReadOnlyList<string> BadgePatterns { get; } =
    [
        @"(?<count>\d+)\s+(?:new\s+|unread\s+)*(?:notifications?|messages?|e-?mails?|mails?|items?|chats?|mentions?|alerts?)\b",
        @"(?<count>\d+)\s+(?:new|unread)\b",
        @"\b(?:new|unread)\s+(?:notifications?|messages?|e-?mails?|mails?|activity|items?|chats?|mentions?|alerts?)\b",
    ];

    /// <summary>Gets the built-in suffixes removed from button names.</summary>
    public IReadOnlyList<string> IgnoredNameSuffixes { get; } = [" pinned"];

    /// <summary>Gets the built-in taskbar button hosts.</summary>
    public IReadOnlyList<TaskbarHostSettings> TaskbarHosts { get; } =
    [
        new() { WindowClassName = "Windows.UI.Composition.DesktopWindowContentBridge", ButtonClassName = "Taskbar.TaskListButtonAutomationPeer" },
        new() { WindowClassName = "MSTaskListWClass", ButtonClassName = null },
    ];

    /// <summary>
    /// Creates a settings object holding every default, as written to a new <c>settings.json</c>.
    /// </summary>
    /// <returns>The default settings.</returns>
    public BadgeBarSettings CreateDefaultSettings()
    {
        var settings = new BadgeBarSettings();
        PostConfigure(Options.DefaultName, settings);
        return settings;
    }

    /// <inheritdoc />
    public void PostConfigure(string? name, BadgeBarSettings options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var detection = options.Detection;
        if (detection.BadgePatterns.Length == 0)
        {
            detection.BadgePatterns = [.. BadgePatterns];
        }

        if (detection.IgnoredNameSuffixes.Length == 0)
        {
            detection.IgnoredNameSuffixes = [.. IgnoredNameSuffixes];
        }

        if (detection.TaskbarHosts.Length == 0)
        {
            detection.TaskbarHosts =
            [
                .. TaskbarHosts.Select(h => new TaskbarHostSettings { WindowClassName = h.WindowClassName, ButtonClassName = h.ButtonClassName }),
            ];
        }
    }
}
