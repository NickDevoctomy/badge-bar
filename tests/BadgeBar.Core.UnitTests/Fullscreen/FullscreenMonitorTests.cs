using BadgeBar.Core.Fullscreen;
using BadgeBar.Core.Settings;
using BadgeBar.UnitTests.TestDoubles;
using Microsoft.Extensions.Time.Testing;

namespace BadgeBar.Core.UnitTests.Fullscreen;

public sealed class FullscreenMonitorTests
{
    private readonly IFullscreenDetector _detector = Substitute.For<IFullscreenDetector>();
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor();
    private readonly FakeTimeProvider _time = new();

    [Fact]
    public void GivenAFullscreenApp_WhenStarted_ThenItIsDetectedAtOnce()
    {
        // Arrange
        _detector.IsFullscreenActive().Returns(true);
        using var monitor = CreateMonitor();

        // Act
        monitor.Start();

        // Assert
        Assert.True(monitor.IsFullscreen);
    }

    [Fact]
    public void GivenChangingState_WhenPolling_ThenItRaisesOnlyOnChange()
    {
        // Arrange
        _detector.IsFullscreenActive().Returns(false, true, true, false);
        using var monitor = CreateMonitor();
        var raised = new List<bool>();
        monitor.Changed += (_, e) => raised.Add(e.Value);
        monitor.Start();

        // Act
        _time.Advance(TimeSpan.FromSeconds(1));
        _time.Advance(TimeSpan.FromSeconds(1));
        _time.Advance(TimeSpan.FromSeconds(1));

        // Assert
        Assert.Equal([true, false], raised);
    }

    [Fact]
    public void GivenHidingForFullscreenIsOff_WhenStarted_ThenItNeverReportsFullscreen()
    {
        // Arrange
        _settings.CurrentValue.Behavior.HideWhenFullscreen = false;
        _detector.IsFullscreenActive().Returns(true);
        using var monitor = CreateMonitor();

        // Act
        monitor.Start();

        // Assert
        Assert.False(monitor.IsFullscreen);
        _detector.DidNotReceive().IsFullscreenActive();
    }

    [Fact]
    public void GivenAStartedMonitor_WhenStartedAgain_ThenItChecksOnlyOnce()
    {
        // Arrange
        using var monitor = CreateMonitor();

        // Act
        monitor.Start();
        monitor.Start();

        // Assert
        _detector.Received(1).IsFullscreenActive();
    }

    [Fact]
    public void GivenAStartedMonitor_WhenDisposed_ThenPollingStops()
    {
        // Arrange
        var monitor = CreateMonitor();
        monitor.Start();
        _detector.ClearReceivedCalls();

        // Act
        monitor.Dispose();
        _time.Advance(TimeSpan.FromSeconds(5));

        // Assert
        _detector.DidNotReceive().IsFullscreenActive();
    }

    [Fact]
    public void GivenAnUnstartedMonitor_WhenDisposed_ThenNothingFails()
    {
        // Arrange
        var monitor = CreateMonitor();

        // Act
        var exception = Record.Exception(monitor.Dispose);

        // Assert
        Assert.Null(exception);
    }

    private FullscreenMonitor CreateMonitor() => new(_detector, _settings, _time, new InlineDispatcher());
}
