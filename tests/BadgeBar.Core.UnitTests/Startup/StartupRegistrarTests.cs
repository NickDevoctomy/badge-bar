using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Startup;
using BadgeBar.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace BadgeBar.Core.UnitTests.Startup;

public sealed class StartupRegistrarTests
{
    private const string ExePath = @"C:\Apps\BadgeBar\BadgeBar.exe";
    private const string CommandLine = "\"" + ExePath + "\"";

    private readonly IRunKey _runKey = Substitute.For<IRunKey>();
    private readonly IExecutablePathProvider _executable = Substitute.For<IExecutablePathProvider>();
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor();

    public StartupRegistrarTests()
    {
        _executable.ExecutablePath.Returns(ExePath);
        _runKey.GetValue(StartupRegistrar.ValueName).Returns((string?)null);
    }

    [Fact]
    public void GivenLaunchAtLoginAndNoEntry_WhenStarted_ThenTheEntryIsAdded()
    {
        // Arrange
        using var registrar = CreateRegistrar();

        // Act
        registrar.Start();

        // Assert
        _runKey.Received(1).SetValue(StartupRegistrar.ValueName, CommandLine);
    }

    [Fact]
    public void GivenLaunchAtLoginAndAMatchingEntry_WhenStarted_ThenItIsLeftAlone()
    {
        // Arrange
        _runKey.GetValue(StartupRegistrar.ValueName).Returns(CommandLine.ToUpperInvariant());
        using var registrar = CreateRegistrar();

        // Act
        registrar.Start();

        // Assert
        _runKey.DidNotReceiveWithAnyArgs().SetValue(default!, default!);
    }

    [Fact]
    public void GivenLaunchAtLoginAndAStaleEntry_WhenStarted_ThenTheEntryIsReplaced()
    {
        // Arrange
        _runKey.GetValue(StartupRegistrar.ValueName).Returns("\"C:\\Old\\BadgeBar.exe\"");
        using var registrar = CreateRegistrar();

        // Act
        registrar.Start();

        // Assert
        _runKey.Received(1).SetValue(StartupRegistrar.ValueName, CommandLine);
    }

    [Fact]
    public void GivenLaunchAtLoginOffAndAnEntry_WhenStarted_ThenTheEntryIsRemoved()
    {
        // Arrange
        _settings.CurrentValue.Behavior.LaunchAtLogin = false;
        _runKey.GetValue(StartupRegistrar.ValueName).Returns(CommandLine);
        using var registrar = CreateRegistrar();

        // Act
        registrar.Start();

        // Assert
        _runKey.Received(1).DeleteValue(StartupRegistrar.ValueName);
    }

    [Fact]
    public void GivenLaunchAtLoginOffAndNoEntry_WhenStarted_ThenNothingChanges()
    {
        // Arrange
        _settings.CurrentValue.Behavior.LaunchAtLogin = false;
        using var registrar = CreateRegistrar();

        // Act
        registrar.Start();

        // Assert
        _runKey.DidNotReceiveWithAnyArgs().DeleteValue(default!);
        _runKey.DidNotReceiveWithAnyArgs().SetValue(default!, default!);
    }

    [Fact]
    public void GivenAStartedRegistrar_WhenTheSettingChanges_ThenTheChangeIsApplied()
    {
        // Arrange
        using var registrar = CreateRegistrar();
        registrar.Start();
        _runKey.GetValue(StartupRegistrar.ValueName).Returns(CommandLine);

        // Act
        _settings.Set(new TestSettings().Create(s => s.Behavior.LaunchAtLogin = false));

        // Assert
        _runKey.Received(1).DeleteValue(StartupRegistrar.ValueName);
    }

    [Fact]
    public void GivenTheRegistryFails_WhenStarted_ThenTheErrorIsSwallowed()
    {
        // Arrange
        _runKey.GetValue(StartupRegistrar.ValueName).Returns(_ => throw new UnauthorizedAccessException());
        using var registrar = CreateRegistrar();

        // Act
        var exception = Record.Exception(registrar.Start);

        // Assert
        Assert.Null(exception);
        _runKey.DidNotReceiveWithAnyArgs().SetValue(default!, default!);
    }

    [Fact]
    public void GivenAStartedRegistrar_WhenStartedAgain_ThenItSubscribesOnce()
    {
        // Arrange
        using var registrar = CreateRegistrar();

        // Act
        registrar.Start();
        registrar.Start();

        // Assert
        Assert.Equal(1, _settings.ListenerCount);
    }

    [Fact]
    public void GivenAStartedRegistrar_WhenDisposed_ThenItStopsListening()
    {
        // Arrange
        var registrar = CreateRegistrar();
        registrar.Start();

        // Act
        registrar.Dispose();

        // Assert
        Assert.Equal(0, _settings.ListenerCount);
    }

    private StartupRegistrar CreateRegistrar() => new(_runKey, _executable, _settings, NullLogger<StartupRegistrar>.Instance);
}
