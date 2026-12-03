using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using BadgeBar.Core.Hosting;
using BadgeBar.Core.Icons;
using BadgeBar.Core.Native;
using BadgeBar.Core.Presentation;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Threading;
using BadgeBar.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.UnitTests.Hosting;

public sealed class CoreServiceModuleTests
{
    [Fact]
    public void GivenTheNativeAdapters_WhenRegistering_ThenTheContainerIsValidAndStartsEverything()
    {
        // Arrange
        var services = CreateServicesWithNativeFakes();

        // Act
        new CoreServiceModule().Register(services);
        using var provider = Build(services);

        // Assert
        var startables = provider.GetServices<IStartable>().Select(s => s.GetType().Name).ToList();
        Assert.Equal(
            ["BadgeMonitor", "TaskbarTracker", "FullscreenMonitor", "BarPresenceCoordinator", "DimController", "PixelShiftController", "StartupRegistrar"],
            startables);
        Assert.Same(provider.GetRequiredService<IBarPresenceCoordinator>(), provider.GetServices<IStartable>().OfType<IBarPresenceCoordinator>().Single());
    }

    [Fact]
    public void GivenARegisteredContainer_WhenReadingSettings_ThenTheDefaultsAreApplied()
    {
        // Arrange
        var services = CreateServicesWithNativeFakes();
        new CoreServiceModule().Register(services);
        using var provider = Build(services);

        // Act
        var settings = provider.GetRequiredService<IOptions<BadgeBarSettings>>().Value;

        // Assert
        Assert.NotEmpty(settings.Detection.BadgePatterns);
        Assert.NotEmpty(settings.Detection.TaskbarHosts);
    }

    [Fact]
    public void GivenAFileSystemAlreadyRegistered_WhenRegistering_ThenItIsKept()
    {
        // Arrange
        var services = CreateServicesWithNativeFakes();
        var fileSystem = new MockFileSystem();
        services.AddSingleton<IFileSystem>(fileSystem);

        // Act
        new CoreServiceModule().Register(services);
        using var provider = Build(services);

        // Assert
        Assert.Same(fileSystem, provider.GetRequiredService<IFileSystem>());
    }

    [Fact]
    public void GivenNoServiceCollection_WhenRegistering_ThenThrows()
    {
        // Arrange
        var module = new CoreServiceModule();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => module.Register(null!));
    }

    private static ServiceCollection CreateServicesWithNativeFakes()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddSingleton(Substitute.For<IWindowInspector>());
        services.AddSingleton(Substitute.For<IWinEventHookFactory>());
        services.AddSingleton(Substitute.For<IUserNotificationState>());
        services.AddSingleton(Substitute.For<ITaskbarAutomation>());
        services.AddSingleton(Substitute.For<IAppIconLoader>());
        services.AddSingleton(Substitute.For<IRunKey>());
        services.AddSingleton(Substitute.For<IExecutablePathProvider>());
        services.AddSingleton(Substitute.For<IAppWindowSource>());
        services.AddSingleton(Substitute.For<IAppLocator>());
        services.AddSingleton(Substitute.For<IWindowActivator>());
        services.AddSingleton(Substitute.For<IShellLauncher>());
        services.AddSingleton<IUiDispatcher>(new InlineDispatcher());
        services.AddSingleton<IAppPaths>(new AppPaths(@"C:\data"));
        return services;
    }

    private static ServiceProvider Build(ServiceCollection services) =>
        services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
}
