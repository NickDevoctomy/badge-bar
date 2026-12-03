using BadgeBar.Core.Native;
using Microsoft.Extensions.Logging;

namespace BadgeBar.Core.Badges;

/// <summary>
/// Activates an app by finding its window and bringing it to the front, or by launching it through the shell.
/// </summary>
/// <remarks>
/// <para>
/// Pressing the taskbar button through UI Automation does nothing while an auto-hidden taskbar is hidden,
/// so the app's window is found directly. A window matches when its AppUserModelID equals the app ID, or when
/// its process runs the executable the app ID launches (apps such as Signal and Outlook set their ID
/// process-wide, where other processes cannot read it).
/// </para>
/// <para>
/// If Windows refuses the foreground change the window flashes instead, and nothing is launched.
/// When no window is found (for example the app is minimised to the notification area) the app is launched
/// through <c>shell:AppsFolder</c>. Messaging apps are single-instance, so that brings the running copy forward.
/// </para>
/// </remarks>
public sealed partial class WindowAppActivator : IAppActivator
{
    private const string AppsFolderPrefix = @"shell:AppsFolder\";

    private readonly IAppWindowSource _windows;
    private readonly IAppLocator _locator;
    private readonly IWindowActivator _activator;
    private readonly IShellLauncher _shell;
    private readonly ILogger<WindowAppActivator> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="WindowAppActivator"/> class.
    /// </summary>
    /// <param name="windows">Lists switchable windows.</param>
    /// <param name="locator">Resolves app IDs to executables.</param>
    /// <param name="activator">Brings windows to the front.</param>
    /// <param name="shell">Launches apps.</param>
    /// <param name="logger">The logger.</param>
    public WindowAppActivator(
        IAppWindowSource windows,
        IAppLocator locator,
        IWindowActivator activator,
        IShellLauncher shell,
        ILogger<WindowAppActivator> logger)
    {
        _windows = windows;
        _locator = locator;
        _activator = activator;
        _shell = shell;
        _logger = logger;
    }

    /// <inheritdoc />
    public Task<bool> ActivateAsync(string appId, CancellationToken cancellationToken = default) =>
        Task.Run(() => Activate(appId), cancellationToken);

    private static bool Matches(AppWindow window, string appId, string? executablePath) =>
        string.Equals(window.AppUserModelId, appId, StringComparison.OrdinalIgnoreCase)
        || (executablePath is not null && string.Equals(window.ExecutablePath, executablePath, StringComparison.OrdinalIgnoreCase));

    private bool Activate(string appId)
    {
        try
        {
            var isPath = Path.IsPathFullyQualified(appId);
            var executablePath = isPath ? appId : _locator.GetExecutablePath(appId);
            var window = _windows.GetAppWindows().FirstOrDefault(w => Matches(w, appId, executablePath));

            if (window is not null)
            {
                if (!_activator.Activate(window.Handle))
                {
                    LogForegroundRefused(appId);
                }

                return true;
            }

            LogLaunching(appId);
            _shell.Open(isPath ? appId : AppsFolderPrefix + appId);
            return true;
        }
#pragma warning disable CA1031 // Activation is best effort; a failure must not crash the UI.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            LogActivationFailed(appId, ex);
            return false;
        }
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Windows did not let {AppId} take the foreground; it will flash instead")]
    private partial void LogForegroundRefused(string appId);

    [LoggerMessage(Level = LogLevel.Debug, Message = "No window to activate for {AppId}; launching it instead")]
    private partial void LogLaunching(string appId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Could not activate {AppId}")]
    private partial void LogActivationFailed(string appId, Exception exception);
}
