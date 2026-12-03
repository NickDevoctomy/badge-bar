using BadgeBar.Core.Settings;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Badges;

/// <summary>
/// Strips the <c>"Appid: "</c> prefix Windows 11 puts on taskbar button automation IDs.
/// </summary>
public sealed class AppIdResolver : IAppIdResolver
{
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppIdResolver"/> class.
    /// </summary>
    /// <param name="settings">The current settings.</param>
    public AppIdResolver(IOptionsMonitor<BadgeBarSettings> settings)
    {
        _settings = settings;
    }

    /// <inheritdoc />
    public string Resolve(string automationId, string appName)
    {
        var id = automationId;
        var prefix = _settings.CurrentValue.Detection.AppIdPrefix;
        if (!string.IsNullOrEmpty(prefix) && id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            id = id[prefix.Length..];
        }

        id = id.Trim();
        return id.Length > 0 ? id : appName;
    }
}
