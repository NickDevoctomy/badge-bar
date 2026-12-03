using BadgeBar.Core.Hosting;
using BadgeBar.Core.Icons;
using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Threading;
using BadgeBar.Hosting;
using BadgeBar.Logging;
using BadgeBar.UnitTests.TestDoubles;
using BadgeBar.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Serilog.Core;

namespace BadgeBar.UnitTests.Hosting;

public sealed class AppServiceModuleTests
{
    [Fact]
    public void GivenCoreAndNativeFakes_WhenRegistering_ThenTheContainerIsValid()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddSingleton(Substitute.For<IWindowInspector>());
        services.AddSingleton(Substitute.For<IWinEventHookFactory>());
        services.AddSingleton(Substitute.For<IUserNotificationState>());
        services.AddSingleton(Substitute.For<ITaskbarAutomation>());
        services.AddSingleton(Substitute.For<IAppIconLoader>());
        services.AddSingleton(Substitute.For<IOverlayWindowNative>());
        services.AddSingleton(Substitute.For<IRunKey>());
        services.AddSingleton(Substitute.For<IExecutablePathProvider>());
        services.AddSingleton(Substitute.For<IAppWindowSource>());
        services.AddSingleton(Substitute.For<IAppLocator>());
        services.AddSingleton(Substitute.For<IWindowActivator>());
        services.AddSingleton(Substitute.For<IShellLauncher>());
        services.AddSingleton(Substitute.For<IAppLifetime>());
        services.AddSingleton<IUiDispatcher>(new InlineDispatcher());
        services.AddSingleton<IAppPaths>(new AppPaths(@"C:\data"));
        services.AddSingleton(new LoggingLevelSwitch());
        new CoreServiceModule().Register(services);

        // Act
        new AppServiceModule().Register(services);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        // Assert
        Assert.IsType<LogLevelSynchronizer>(provider.GetServices<IStartable>().Last());
        Assert.NotNull(provider.GetRequiredService<BarViewModel>());
        Assert.NotNull(provider.GetRequiredService<BarMenuViewModel>());
        Assert.NotNull(provider.GetRequiredService<SettingsViewModel>());
        Assert.NotNull(provider.GetRequiredService<AboutViewModel>());
        Assert.Equal("Badge Bar", provider.GetRequiredService<IAppInfo>().ProductName);
    }

    [Fact]
    public void GivenNoServiceCollection_WhenRegistering_ThenThrows()
    {
        // Arrange
        var module = new AppServiceModule();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => module.Register(null!));
    }
}
