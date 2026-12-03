using System.Diagnostics.CodeAnalysis;
using BadgeBar.Core.Hosting;
using BadgeBar.Core.Icons;
using BadgeBar.Core.Native;
using Microsoft.Extensions.DependencyInjection;

namespace BadgeBar.Interop;

/// <summary>
/// Registers the Windows implementations of the <c>BadgeBar.Core.Native</c> interfaces.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Registration only; resolution is verified by the composition tests.")]
public sealed class InteropServiceModule : IServiceModule
{
    /// <inheritdoc />
    public void Register(IServiceCollection services)
    {
        services.AddSingleton<IWindowInspector, Win32WindowInspector>();
        services.AddSingleton<IWinEventHookFactory, WinEventHookFactory>();
        services.AddSingleton<IUserNotificationState, ShellUserNotificationState>();
        services.AddSingleton<ITaskbarAutomation, FlaUiTaskbarAutomation>();
        services.AddSingleton<IAppIconLoader, ShellIconLoader>();
        services.AddSingleton<IOverlayWindowNative, OverlayWindowNative>();
        services.AddSingleton<IRunKey, RegistryRunKey>();
        services.AddSingleton<IExecutablePathProvider, ProcessExecutablePathProvider>();
        services.AddSingleton<IShellLauncher, ShellLauncher>();
        services.AddSingleton<IAppWindowSource, Win32AppWindowSource>();
        services.AddSingleton<IAppLocator, ShellAppLocator>();
        services.AddSingleton<IWindowActivator, Win32WindowActivator>();
    }
}
