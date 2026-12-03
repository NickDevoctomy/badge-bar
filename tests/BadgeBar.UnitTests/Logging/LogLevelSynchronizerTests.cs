using BadgeBar.Logging;
using BadgeBar.UnitTests.TestDoubles;
using Serilog.Core;
using Serilog.Events;

namespace BadgeBar.UnitTests.Logging;

public sealed class LogLevelSynchronizerTests
{
    private readonly LoggingLevelSwitch _switch = new(LogEventLevel.Fatal);

    [Theory]
    [InlineData("Debug", LogEventLevel.Debug)]
    [InlineData("warning", LogEventLevel.Warning)]
    [InlineData("Verbose", LogEventLevel.Verbose)]
    [InlineData("Trace", LogEventLevel.Verbose)]
    [InlineData("Critical", LogEventLevel.Fatal)]
    [InlineData("None", LogEventLevel.Fatal)]
    [InlineData("Information", LogEventLevel.Information)]
    [InlineData("chatty", LogEventLevel.Information)]
    [InlineData("42", LogEventLevel.Information)]
    [InlineData("", LogEventLevel.Information)]
    [InlineData(null, LogEventLevel.Information)]
    public void GivenAConfiguredLevel_WhenStarted_ThenTheSwitchMatchesIt(string? level, LogEventLevel expected)
    {
        // Arrange
        using var synchronizer = new LogLevelSynchronizer(_switch, new TestSettings().Monitor(s => s.Behavior.LogLevel = level!));

        // Act
        synchronizer.Start();

        // Assert
        Assert.Equal(expected, _switch.MinimumLevel);
    }

    [Fact]
    public void GivenAStartedSynchronizer_WhenTheLevelChanges_ThenTheSwitchFollows()
    {
        // Arrange
        var settings = new TestSettings().Monitor();
        using var synchronizer = new LogLevelSynchronizer(_switch, settings);
        synchronizer.Start();
        synchronizer.Start();

        // Act
        settings.Set(new TestSettings().Create(s => s.Behavior.LogLevel = "Error"));

        // Assert
        Assert.Equal(LogEventLevel.Error, _switch.MinimumLevel);
        Assert.Equal(1, settings.ListenerCount);
    }

    [Fact]
    public void GivenAStartedSynchronizer_WhenDisposed_ThenItStopsListening()
    {
        // Arrange
        var settings = new TestSettings().Monitor();
        var synchronizer = new LogLevelSynchronizer(_switch, settings);
        synchronizer.Start();

        // Act
        synchronizer.Dispose();

        // Assert
        Assert.Equal(0, settings.ListenerCount);
    }
}
