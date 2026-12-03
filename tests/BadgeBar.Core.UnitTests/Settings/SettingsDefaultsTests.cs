using BadgeBar.Core.Settings;

namespace BadgeBar.Core.UnitTests.Settings;

public sealed class SettingsDefaultsTests
{
    private readonly SettingsDefaults _defaults = new();

    [Fact]
    public void GivenEmptyLists_WhenPostConfiguring_ThenDefaultsAreFilledIn()
    {
        // Arrange
        var settings = new BadgeBarSettings();

        // Act
        _defaults.PostConfigure(null, settings);

        // Assert
        Assert.Equal(_defaults.BadgePatterns, settings.Detection.BadgePatterns);
        Assert.Equal(_defaults.IgnoredNameSuffixes, settings.Detection.IgnoredNameSuffixes);
        Assert.Equal(
            _defaults.TaskbarHosts.Select(h => (h.WindowClassName, h.ButtonClassName)),
            settings.Detection.TaskbarHosts.Select(h => (h.WindowClassName, h.ButtonClassName)));
    }

    [Fact]
    public void GivenFilledInHosts_WhenChangingThem_ThenTheDefaultsAreUnchanged()
    {
        // Arrange
        var settings = new BadgeBarSettings();
        _defaults.PostConfigure(null, settings);

        // Act
        settings.Detection.TaskbarHosts[0].WindowClassName = "changed";

        // Assert
        Assert.NotEqual("changed", _defaults.TaskbarHosts[0].WindowClassName);
    }

    [Fact]
    public void GivenUserLists_WhenPostConfiguring_ThenTheyAreKept()
    {
        // Arrange
        var hosts = new[] { new TaskbarHostSettings { WindowClassName = "Custom" } };
        var settings = new BadgeBarSettings();
        settings.Detection.BadgePatterns = ["mine"];
        settings.Detection.IgnoredNameSuffixes = [" épinglé"];
        settings.Detection.TaskbarHosts = hosts;

        // Act
        _defaults.PostConfigure(null, settings);

        // Assert
        Assert.Equal(["mine"], settings.Detection.BadgePatterns);
        Assert.Equal([" épinglé"], settings.Detection.IgnoredNameSuffixes);
        Assert.Same(hosts, settings.Detection.TaskbarHosts);
    }

    [Fact]
    public void GivenNullOptions_WhenPostConfiguring_ThenThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _defaults.PostConfigure(null, null!));
    }

    [Fact]
    public void GivenNothing_WhenCreatingDefaultSettings_ThenEveryDefaultIsPresent()
    {
        // Act
        var settings = _defaults.CreateDefaultSettings();

        // Assert
        Assert.NotEmpty(settings.Detection.BadgePatterns);
        Assert.Equal(1000, settings.Detection.PollingIntervalMilliseconds);
        Assert.Equal(BarPosition.SameAsTaskbar, settings.Appearance.BarPosition);
        Assert.True(settings.Behavior.HideWhenTaskbarShown);
        Assert.True(settings.Behavior.LaunchAtLogin);
    }
}
