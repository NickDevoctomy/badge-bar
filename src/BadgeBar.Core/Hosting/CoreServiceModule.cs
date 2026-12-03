using System.IO.Abstractions;
using BadgeBar.Core.Badges;
using BadgeBar.Core.Fullscreen;
using BadgeBar.Core.Presentation;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Startup;
using BadgeBar.Core.Taskbar;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Hosting;

/// <summary>
/// Registers Badge Bar's platform-neutral services.
/// </summary>
/// <remarks>
/// The host must also register the native adapters (<c>BadgeBar.Core.Native</c> interfaces),
/// <see cref="Threading.IUiDispatcher"/>, <see cref="IAppPaths"/> and bind <see cref="BadgeBarSettings"/>.
/// The real file system is registered unless one is already present.
/// </remarks>
public sealed class CoreServiceModule : IServiceModule
{
    /// <inheritdoc />
    public void Register(IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddOptions<BadgeBarSettings>();
        services.AddSingleton<SettingsDefaults>();
        services.AddSingleton<IPostConfigureOptions<BadgeBarSettings>>(sp => sp.GetRequiredService<SettingsDefaults>());
        services.AddSingleton(TimeProvider.System);
        services.TryAddSingleton<IFileSystem, FileSystem>();
        services.AddSingleton<ISettingsWriter, SettingsWriter>();

        services.AddSingleton<ITaskbarButtonSource, TaskbarButtonSource>();
        services.AddSingleton<IBadgeTextParser, BadgeTextParser>();
        services.AddSingleton<IAppIdResolver, AppIdResolver>();
        services.AddSingleton<IAppFilter, AppFilter>();
        services.AddSingleton<IBadgeScanner, BadgeScanner>();
        services.AddSingleton<IAppActivator, WindowAppActivator>();
        services.AddSingleton<ITaskbarGeometryAnalyzer, TaskbarGeometryAnalyzer>();
        services.AddSingleton<IFullscreenDetector, FullscreenDetector>();
        services.AddSingleton<IBarLayoutCalculator, BarLayoutCalculator>();
        services.AddSingleton<IApplicationStarter, ApplicationStarter>();

        AddStartable<IBadgeMonitor, BadgeMonitor>(services);
        AddStartable<ITaskbarTracker, TaskbarTracker>(services);
        AddStartable<IFullscreenMonitor, FullscreenMonitor>(services);
        AddStartable<IBarPresenceCoordinator, BarPresenceCoordinator>(services);
        AddStartable<IDimController, DimController>(services);
        AddStartable<IPixelShiftController, PixelShiftController>(services);
        services.AddSingleton<StartupRegistrar>();
        services.AddSingleton<IStartable>(sp => sp.GetRequiredService<StartupRegistrar>());
    }

    private static void AddStartable<TService, TImplementation>(IServiceCollection services)
        where TService : class
        where TImplementation : class, TService, IStartable
    {
        services.AddSingleton<TImplementation>();
        services.AddSingleton<TService>(sp => sp.GetRequiredService<TImplementation>());
        services.AddSingleton<IStartable>(sp => sp.GetRequiredService<TImplementation>());
    }
}
