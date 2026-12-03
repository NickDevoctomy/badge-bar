using BadgeBar.Core.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Badges;

/// <summary>
/// Turns taskbar buttons into a de-duplicated, filtered list of badges.
/// </summary>
public sealed partial class BadgeScanner : IBadgeScanner
{
    private readonly ITaskbarButtonSource _buttons;
    private readonly IBadgeTextParser _parser;
    private readonly IAppIdResolver _appIds;
    private readonly IAppFilter _filter;
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly ILogger<BadgeScanner> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="BadgeScanner"/> class.
    /// </summary>
    /// <param name="buttons">The taskbar button source.</param>
    /// <param name="parser">The badge text parser.</param>
    /// <param name="appIds">The app ID resolver.</param>
    /// <param name="filter">The allow/deny filter.</param>
    /// <param name="settings">The current settings.</param>
    /// <param name="logger">The logger.</param>
    public BadgeScanner(
        ITaskbarButtonSource buttons,
        IBadgeTextParser parser,
        IAppIdResolver appIds,
        IAppFilter filter,
        IOptionsMonitor<BadgeBarSettings> settings,
        ILogger<BadgeScanner> logger)
    {
        _buttons = buttons;
        _parser = parser;
        _appIds = appIds;
        _filter = filter;
        _settings = settings;
        _logger = logger;
    }

    /// <inheritdoc />
    public IReadOnlyList<TaskbarBadge> Scan()
    {
        var showCountless = _settings.CurrentValue.Appearance.ShowCountlessBadges;
        var badges = new List<TaskbarBadge>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var button in _buttons.GetButtons())
        {
            LogButton(button.Name, button.AutomationId, button.OverlayDescription);

            var reading = _parser.Parse(button.Name, button.OverlayDescription);
            if (reading.Badge is null || (reading.Badge.Count is null && !showCountless))
            {
                continue;
            }

            var appId = _appIds.Resolve(button.AutomationId, reading.AppName);
            if (_filter.IsAllowed(appId, reading.AppName) && seen.Add(appId))
            {
                badges.Add(new TaskbarBadge(appId, reading.AppName, reading.Badge.Count, reading.Badge.Description));
            }
        }

        return badges;
    }

    [LoggerMessage(Level = LogLevel.Trace, Message = "Taskbar button {Name} ({AutomationId}) overlay {Overlay}")]
    private partial void LogButton(string name, string automationId, string? overlay);
}
