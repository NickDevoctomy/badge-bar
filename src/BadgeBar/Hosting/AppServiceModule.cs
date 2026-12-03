using BadgeBar.Core.Hosting;
using BadgeBar.Icons;
using BadgeBar.Logging;
using BadgeBar.ViewModels;
using BadgeBar.Views;
using Microsoft.Extensions.DependencyInjection;

namespace BadgeBar.Hosting;

/// <summary>
/// Registers the WPF app's view models, views and presentation services.
/// </summary>
public sealed class AppServiceModule : IServiceModule
{
    /// <inheritdoc />
    public void Register(IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<IIconImageFactory, IconImageFactory>();
        services.AddSingleton<IAppIconProvider, CachingAppIconProvider>();
        services.AddSingleton<IBrushFactory, BrushFactory>();
        services.AddSingleton<IBadgeItemFactory, BadgeItemFactory>();
        services.AddSingleton<BarViewModel>();
        services.AddSingleton<BarMenuViewModel>();
        services.AddSingleton<IAppInfo>(new AssemblyAppInfo(typeof(App).Assembly));
        services.AddSingleton<IDialogService, WpfDialogService>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<SettingsWindow>();
        services.AddSingleton<Func<SettingsWindow>>(sp => () => sp.GetRequiredService<SettingsWindow>());
        services.AddTransient<AboutViewModel>();
        services.AddTransient<AboutWindow>();
        services.AddSingleton<Func<AboutWindow>>(sp => () => sp.GetRequiredService<AboutWindow>());
        services.AddSingleton<OverlayWindow>();
        services.AddSingleton<TrayIconHost>();
        services.AddSingleton<LogLevelSynchronizer>();
        services.AddSingleton<IStartable>(sp => sp.GetRequiredService<LogLevelSynchronizer>());
    }
}
