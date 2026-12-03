using BadgeBar.Core.Badges;
using BadgeBar.Core.Settings;
using BadgeBar.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace BadgeBar.Core.UnitTests.Badges;

public sealed class BadgeMonitorTests
{
    private static readonly TaskbarBadge Signal = new("signal", "Signal", 2, "2 unread messages");
    private static readonly TaskbarBadge Outlook = new("outlook", "Outlook", null, "new email");

    private readonly IBadgeScanner _scanner = Substitute.For<IBadgeScanner>();
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor();
    private readonly FakeTimeProvider _time = new();
    private readonly QueuedDispatcher _dispatcher = new();

    [Fact]
    public void GivenANewMonitor_WhenStarted_ThenItScansAtOnceAndPublishesOnTheUiThread()
    {
        // Arrange
        _scanner.Scan().Returns([Signal]);
        using var monitor = CreateMonitor();
        var raised = new List<IReadOnlyList<TaskbarBadge>>();
        monitor.BadgesChanged += (_, e) => raised.Add(e.Value);

        // Act
        monitor.Start();
        _time.Advance(TimeSpan.Zero);
        var beforeUiThreadRuns = monitor.Current;
        _dispatcher.RunAll();

        // Assert
        Assert.Empty(beforeUiThreadRuns);
        Assert.Equal([Signal], monitor.Current);
        Assert.Single(raised);
    }

    [Fact]
    public void GivenRepeatedScans_WhenPolling_ThenItRaisesOnlyWhenBadgesChange()
    {
        // Arrange
        _scanner.Scan().Returns([Signal], [Signal], [Signal, Outlook]);
        using var monitor = CreateMonitor();
        var raised = 0;
        monitor.BadgesChanged += (_, _) => raised++;
        monitor.Start();

        // Act
        Tick();
        Tick();
        Tick();

        // Assert
        Assert.Equal(2, raised);
        Assert.Equal([Signal, Outlook], monitor.Current);
    }

    [Fact]
    public void GivenFailingScans_WhenPolling_ThenItKeepsGoing()
    {
        // Arrange
        _scanner.Scan().Returns(
            _ => throw new InvalidOperationException("Explorer restarting"),
            _ => throw new InvalidOperationException("still restarting"),
            _ => [Signal]);
        using var monitor = CreateMonitor();
        monitor.Start();

        // Act
        Tick();
        Tick();
        Tick();

        // Assert
        Assert.Equal([Signal], monitor.Current);
    }

    [Fact]
    public void GivenAScanStillRunning_WhenTheNextTickArrives_ThenThatTickIsSkipped()
    {
        // Arrange
        var time = new ManualTimeProvider();
        using var monitor = new BadgeMonitor(_scanner, _settings, time, _dispatcher, NullLogger<BadgeMonitor>.Instance);
        var scans = 0;
        _scanner.Scan().Returns(_ =>
        {
            if (scans++ == 0)
            {
                time.Timers[0].Fire();
            }

            return [Signal];
        });
        monitor.Start();

        // Act
        time.Timers[0].Fire();
        time.Timers[0].Fire();

        // Assert
        Assert.Equal(2, scans);
    }

    [Fact]
    public void GivenAStartedMonitor_WhenStartedAgain_ThenNothingMoreHappens()
    {
        // Arrange
        _scanner.Scan().Returns([Signal]);
        using var monitor = CreateMonitor();

        // Act
        monitor.Start();
        monitor.Start();
        _time.Advance(TimeSpan.Zero);

        // Assert
        _scanner.Received(1).Scan();
        Assert.Equal(1, _settings.ListenerCount);
    }

    [Fact]
    public void GivenATinyPollingInterval_WhenSettingsChange_ThenTheIntervalHasAFloor()
    {
        // Arrange
        _scanner.Scan().Returns([]);
        using var monitor = CreateMonitor();
        monitor.Start();
        _time.Advance(TimeSpan.Zero);
        _scanner.ClearReceivedCalls();

        // Act
        _settings.Set(new TestSettings().Create(s => s.Detection.PollingIntervalMilliseconds = 10));
        _time.Advance(TimeSpan.FromMilliseconds(249));
        var scansBeforeFloor = _scanner.ReceivedCalls().Count();
        _time.Advance(TimeSpan.FromMilliseconds(1));

        // Assert
        Assert.Equal(0, scansBeforeFloor);
        _scanner.Received(1).Scan();
    }

    [Fact]
    public void GivenAStartedMonitor_WhenDisposed_ThenPollingAndListeningStop()
    {
        // Arrange
        _scanner.Scan().Returns([]);
        var monitor = CreateMonitor();
        monitor.Start();
        _time.Advance(TimeSpan.Zero);
        _scanner.ClearReceivedCalls();

        // Act
        monitor.Dispose();
        _time.Advance(TimeSpan.FromSeconds(5));

        // Assert
        _scanner.DidNotReceive().Scan();
        Assert.Equal(0, _settings.ListenerCount);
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

    private void Tick()
    {
        _time.Advance(TimeSpan.FromSeconds(1));
        _dispatcher.RunAll();
    }

    private BadgeMonitor CreateMonitor() => new(_scanner, _settings, _time, _dispatcher, NullLogger<BadgeMonitor>.Instance);
}
