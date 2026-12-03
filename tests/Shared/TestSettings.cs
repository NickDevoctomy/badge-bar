using BadgeBar.Core.Settings;

namespace BadgeBar.UnitTests.TestDoubles;

/// <summary>
/// Builds settings the way the app sees them: user values with list defaults filled in.
/// </summary>
public sealed class TestSettings
{
    private readonly SettingsDefaults _defaults = new();

    public BadgeBarSettings Create(Action<BadgeBarSettings>? configure = null)
    {
        var settings = _defaults.CreateDefaultSettings();
        configure?.Invoke(settings);
        return settings;
    }

    public TestOptionsMonitor<BadgeBarSettings> Monitor(Action<BadgeBarSettings>? configure = null) => new(Create(configure));
}
