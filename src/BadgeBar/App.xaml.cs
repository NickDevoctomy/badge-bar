using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Abstractions;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using BadgeBar.Core.Hosting;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Threading;
using BadgeBar.Hosting;
using BadgeBar.Interop;
using BadgeBar.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Core;

namespace BadgeBar;

/// <summary>
/// The composition root: builds the container, starts the services and shows the bar.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Composition root; wiring is verified by the service registration tests.")]
[SuppressMessage("Reliability", "CA1001:Types that own disposable fields should be disposable", Justification = "WPF Application has no Dispose; the fields are disposed in OnExit.")]
public partial class App : Application
{
    private const string SingleInstanceName = @"Local\BadgeBar.SingleInstance";

    private SingleInstanceGuard? _instanceGuard;
    private IHost? _host;

    /// <inheritdoc />
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _instanceGuard = new SingleInstanceGuard(SingleInstanceName);
        if (!_instanceGuard.TryAcquire())
        {
            Shutdown();
            return;
        }

        var paths = new AppPaths(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BadgeBar"));
        new SettingsFileInitializer(new FileSystem(), paths, new SettingsDefaults()).EnsureSettingsFile();

        _host = BuildHost(paths);
        var services = _host.Services;
        var logger = services.GetRequiredService<ILogger<App>>();
        DispatcherUnhandledException += (_, args) => OnUnhandledException(logger, args);

        var frameRate = Math.Clamp(services.GetRequiredService<IOptions<BadgeBarSettings>>().Value.Appearance.AnimationFrameRate, 1, 120);
        Timeline.DesiredFrameRateProperty.OverrideMetadata(typeof(Timeline), new FrameworkPropertyMetadata { DefaultValue = frameRate });

        services.GetRequiredService<IApplicationStarter>().StartAll();
        services.GetRequiredService<OverlayWindow>().Initialize();
        services.GetRequiredService<TrayIconHost>().Initialize();
    }

    /// <inheritdoc />
    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        _instanceGuard?.Dispose();
        base.OnExit(e);
    }

    private static void OnUnhandledException(Microsoft.Extensions.Logging.ILogger logger, DispatcherUnhandledExceptionEventArgs args)
    {
#pragma warning disable CA1848 // One-off crash logging; not on a hot path.
        logger.LogError(args.Exception, "Unhandled UI exception; continuing");
#pragma warning restore CA1848
        args.Handled = true;
    }

    private IHost BuildHost(AppPaths paths)
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings { ContentRootPath = paths.DataDirectory });
        builder.Configuration.AddJsonFile(paths.SettingsFile, optional: true, reloadOnChange: true);

        var levelSwitch = new LoggingLevelSwitch();
        var services = builder.Services;
        services.Configure<BadgeBarSettings>(builder.Configuration);
        services.AddSerilog(logger => logger
            .MinimumLevel.ControlledBy(levelSwitch)
            .WriteTo.File(
                Path.Combine(paths.LogDirectory, "badge-bar-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                formatProvider: System.Globalization.CultureInfo.InvariantCulture));

        services.AddSingleton(levelSwitch);
        services.AddSingleton<IAppPaths>(paths);
        services.AddSingleton<IUiDispatcher>(new WpfUiDispatcher(Dispatcher));
        services.AddSingleton<IAppLifetime>(new WpfAppLifetime(this));

        IServiceModule[] modules = [new CoreServiceModule(), new InteropServiceModule(), new AppServiceModule()];
        foreach (var module in modules)
        {
            module.Register(services);
        }

        return builder.Build();
    }
}
