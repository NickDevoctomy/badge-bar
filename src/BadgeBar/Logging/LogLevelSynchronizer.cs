using BadgeBar.Core.Hosting;
using BadgeBar.Core.Settings;
using Microsoft.Extensions.Options;
using Serilog.Core;
using Serilog.Events;

namespace BadgeBar.Logging;

/// <summary>
/// Keeps the log file's minimum level in line with <see cref="BehaviorSettings.LogLevel"/>, including on hot reload.
/// </summary>
/// <remarks>
/// Accepts both Microsoft.Extensions.Logging names (Trace, Critical) and Serilog names (Verbose, Fatal).
/// Anything unrecognised falls back to Information.
/// </remarks>
public sealed class LogLevelSynchronizer : IStartable, IDisposable
{
    private static readonly Dictionary<string, LogEventLevel> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Trace"] = LogEventLevel.Verbose,
        ["Critical"] = LogEventLevel.Fatal,
        ["None"] = LogEventLevel.Fatal,
    };

    private readonly LoggingLevelSwitch _levelSwitch;
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private IDisposable? _subscription;

    /// <summary>
    /// Initializes a new instance of the <see cref="LogLevelSynchronizer"/> class.
    /// </summary>
    /// <param name="levelSwitch">The switch the file sink is controlled by.</param>
    /// <param name="settings">The current settings.</param>
    public LogLevelSynchronizer(LoggingLevelSwitch levelSwitch, IOptionsMonitor<BadgeBarSettings> settings)
    {
        _levelSwitch = levelSwitch;
        _settings = settings;
    }

    /// <inheritdoc />
    public void Start()
    {
        Apply(_settings.CurrentValue);
        _subscription ??= _settings.OnChange(Apply);
    }

    /// <inheritdoc />
    public void Dispose() => _subscription?.Dispose();

    private static LogEventLevel Parse(string? level)
    {
        if (string.IsNullOrWhiteSpace(level))
        {
            return LogEventLevel.Information;
        }

        if (Aliases.TryGetValue(level, out var alias))
        {
            return alias;
        }

        return Enum.TryParse<LogEventLevel>(level, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed)
            ? parsed
            : LogEventLevel.Information;
    }

    private void Apply(BadgeBarSettings settings) => _levelSwitch.MinimumLevel = Parse(settings.Behavior.LogLevel);
}
