using BadgeBar.Core.Settings;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Badges;

/// <summary>
/// Matches apps against the allow and deny lists by ID or name, ignoring case.
/// </summary>
public sealed class AppFilter : IAppFilter
{
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppFilter"/> class.
    /// </summary>
    /// <param name="settings">The current settings.</param>
    public AppFilter(IOptionsMonitor<BadgeBarSettings> settings)
    {
        _settings = settings;
    }

    /// <inheritdoc />
    public bool IsAllowed(string appId, string appName)
    {
        var detection = _settings.CurrentValue.Detection;
        if (detection.DenyList.Any(Matches))
        {
            return false;
        }

        return detection.AllowList.Length == 0 || detection.AllowList.Any(Matches);

        bool Matches(string entry) =>
            string.Equals(entry, appId, StringComparison.OrdinalIgnoreCase)
            || string.Equals(entry, appName, StringComparison.OrdinalIgnoreCase);
    }
}
