using BadgeBar.Core.Badges;
using BadgeBar.Core.Settings;
using BadgeBar.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace BadgeBar.Core.UnitTests.Badges;

public sealed class BadgeScannerTests
{
    private readonly ITaskbarButtonSource _buttons = Substitute.For<ITaskbarButtonSource>();
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor();

    [Fact]
    public void GivenMixedButtons_WhenScanning_ThenOnlyBadgedAppsAreReturnedInTaskbarOrder()
    {
        // Arrange
        _buttons.GetButtons().Returns(
        [
            Button("Clypse pinned", "Appid: clypse"),
            Button("Signal - 1 running window pinned", "Appid: signal", "2 unread messages"),
            Button("Outlook (classic) - 1 running window pinned", "Appid: outlook", "You have new unread email messages."),
        ]);

        // Act
        var badges = CreateScanner().Scan();

        // Assert
        Assert.Equal(
            [
                new TaskbarBadge("signal", "Signal", 2, "2 unread messages"),
                new TaskbarBadge("outlook", "Outlook (classic)", null, "You have new unread email messages."),
            ],
            badges);
    }

    [Fact]
    public void GivenCountlessBadgesAreHidden_WhenScanning_ThenDotBadgesAreLeftOut()
    {
        // Arrange
        _settings.CurrentValue.Appearance.ShowCountlessBadges = false;
        _buttons.GetButtons().Returns(
        [
            Button("Outlook", "Appid: outlook", "new email"),
            Button("Signal", "Appid: signal", "2 unread messages"),
        ]);

        // Act
        var badges = CreateScanner().Scan();

        // Assert
        Assert.Equal(["signal"], badges.Select(b => b.AppId));
    }

    [Fact]
    public void GivenADeniedApp_WhenScanning_ThenItIsLeftOut()
    {
        // Arrange
        _settings.CurrentValue.Detection.DenyList = ["Signal"];
        _buttons.GetButtons().Returns([Button("Signal", "Appid: signal", "2 unread messages")]);

        // Act
        var badges = CreateScanner().Scan();

        // Assert
        Assert.Empty(badges);
    }

    [Fact]
    public void GivenTheSameAppTwice_WhenScanning_ThenItIsReturnedOnce()
    {
        // Arrange
        _buttons.GetButtons().Returns(
        [
            Button("Signal", "Appid: signal", "2 unread messages"),
            Button("Signal", "Appid: SIGNAL", "2 unread messages"),
        ]);

        // Act
        var badges = CreateScanner().Scan();

        // Assert
        Assert.Single(badges);
    }

    private static TaskbarButton Button(string name, string automationId, string? overlay = null) =>
        new(name, automationId, overlay);

    private BadgeScanner CreateScanner() => new(
        _buttons,
        new BadgeTextParser(_settings, NullLogger<BadgeTextParser>.Instance),
        new AppIdResolver(_settings),
        new AppFilter(_settings),
        _settings,
        NullLogger<BadgeScanner>.Instance);
}
