using BadgeBar.Core.Hosting;
using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Startup;

/// <summary>
/// Keeps the <c>Run</c> registry entry in line with the <see cref="BehaviorSettings.LaunchAtLogin"/> setting.
/// </summary>
public sealed partial class StartupRegistrar : IStartable, IDisposable
{
    /// <summary>The registry value name used for Badge Bar.</summary>
    public const string ValueName = "BadgeBar";

    private readonly IRunKey _runKey;
    private readonly IExecutablePathProvider _executable;
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly ILogger<StartupRegistrar> _logger;
    private IDisposable? _subscription;

    /// <summary>
    /// Initializes a new instance of the <see cref="StartupRegistrar"/> class.
    /// </summary>
    /// <param name="runKey">The current user's Run key.</param>
    /// <param name="executable">The running executable's path.</param>
    /// <param name="settings">The current settings.</param>
    /// <param name="logger">The logger.</param>
    public StartupRegistrar(
        IRunKey runKey,
        IExecutablePathProvider executable,
        IOptionsMonitor<BadgeBarSettings> settings,
        ILogger<StartupRegistrar> logger)
    {
        _runKey = runKey;
        _executable = executable;
        _settings = settings;
        _logger = logger;
    }

    /// <inheritdoc />
    public void Start()
    {
        if (_subscription is not null)
        {
            return;
        }

        Apply(_settings.CurrentValue);
        _subscription = _settings.OnChange(Apply);
    }

    /// <inheritdoc />
    public void Dispose() => _subscription?.Dispose();

    private void Apply(BadgeBarSettings settings)
    {
        try
        {
            var current = _runKey.GetValue(ValueName);
            if (settings.Behavior.LaunchAtLogin)
            {
                var commandLine = $"\"{_executable.ExecutablePath}\"";
                if (!string.Equals(current, commandLine, StringComparison.OrdinalIgnoreCase))
                {
                    _runKey.SetValue(ValueName, commandLine);
                    LogRegistered(commandLine);
                }
            }
            else if (current is not null)
            {
                _runKey.DeleteValue(ValueName);
                LogUnregistered();
            }
        }
#pragma warning disable CA1031 // A registry failure (policy, permissions) must not stop the app.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            LogFailed(ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Registered to launch at login: {CommandLine}")]
    private partial void LogRegistered(string commandLine);

    [LoggerMessage(Level = LogLevel.Information, Message = "Removed launch-at-login entry")]
    private partial void LogUnregistered();

    [LoggerMessage(Level = LogLevel.Warning, Message = "Could not update the launch-at-login entry")]
    private partial void LogFailed(Exception exception);
}
