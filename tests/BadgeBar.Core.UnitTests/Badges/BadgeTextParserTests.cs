using BadgeBar.Core.Badges;
using BadgeBar.Core.Settings;
using BadgeBar.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace BadgeBar.Core.UnitTests.Badges;

public sealed class BadgeTextParserTests
{
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor();

    [Theory]
    [InlineData("Signal - 1 running window pinned", "Signal")]
    [InlineData("Clypse pinned", "Clypse")]
    [InlineData("Outlook (classic) - 1 running window pinned", "Outlook (classic)")]
    [InlineData("  Visual Studio Code - 1 running window  ", "Visual Studio Code")]
    public void GivenAButtonName_WhenParsing_ThenTheAppNameIsExtracted(string name, string expected)
    {
        // Arrange
        var parser = CreateParser();

        // Act
        var reading = parser.Parse(name, null);

        // Assert
        Assert.Equal(expected, reading.AppName);
    }

    [Theory]
    [InlineData("Signal - 1 running window pinned", null)]
    [InlineData("Microsoft Edge - 2 running windows pinned", null)]
    [InlineData("Outlook (new) pinned", null)]
    [InlineData("Spotify pinned", "")]
    [InlineData("Spotify pinned", "   ")]
    public void GivenAnOrdinaryButton_WhenParsing_ThenThereIsNoBadge(string name, string? overlay)
    {
        // Arrange
        var parser = CreateParser();

        // Act
        var reading = parser.Parse(name, overlay);

        // Assert
        Assert.Null(reading.Badge);
    }

    [Theory]
    [InlineData("5 unread messages", 5)]
    [InlineData("3 new notifications", 3)]
    [InlineData("1 New Notification", 1)]
    [InlineData("12 unread", 12)]
    [InlineData("You have 7 new emails", 7)]
    public void GivenAnOverlayWithACount_WhenParsing_ThenTheCountIsRead(string overlay, int expected)
    {
        // Arrange
        var parser = CreateParser();

        // Act
        var badge = parser.Parse("App - 1 running window", overlay).Badge;

        // Assert
        Assert.NotNull(badge);
        Assert.Equal(expected, badge.Count);
        Assert.Equal(overlay, badge.Description);
    }

    [Fact]
    public void GivenACountInTheNameStatus_WhenParsing_ThenTheCountIsRead()
    {
        // Arrange
        var parser = CreateParser();

        // Act
        var badge = parser.Parse("Teams - 1 running window - 4 new notifications pinned", null).Badge;

        // Assert
        Assert.NotNull(badge);
        Assert.Equal(4, badge.Count);
        Assert.Equal("1 running window - 4 new notifications", badge.Description);
    }

    [Fact]
    public void GivenAnOverlayWithWordsButNoNumber_WhenParsing_ThenTheBadgeIsADot()
    {
        // Arrange
        var parser = CreateParser();

        // Act
        var badge = parser.Parse("Outlook (classic) - 1 running window pinned", " You have new unread email messages. ").Badge;

        // Assert
        Assert.NotNull(badge);
        Assert.Null(badge.Count);
        Assert.Equal("You have new unread email messages.", badge.Description);
    }

    [Fact]
    public void GivenAnOverlayCountOfZero_WhenParsing_ThenThereIsNoBadgeEvenIfTheNameHasOne()
    {
        // Arrange
        var parser = CreateParser();

        // Act
        var reading = parser.Parse("Signal - 3 new notifications", "0 Unread Notifications");

        // Assert
        Assert.Equal("Signal", reading.AppName);
        Assert.Null(reading.Badge);
    }

    [Fact]
    public void GivenACountTooLargeForAnInt_WhenParsing_ThenItIsCapped()
    {
        // Arrange
        var parser = CreateParser();

        // Act
        var badge = parser.Parse("App", "99999999999 unread messages").Badge;

        // Assert
        Assert.Equal(int.MaxValue, badge?.Count);
    }

    [Fact]
    public void GivenUnmatchedOverlaysCount_WhenParsingAnUnmatchedOverlay_ThenTheBadgeIsADot()
    {
        // Arrange
        _settings.CurrentValue.Detection.TreatUnmatchedOverlayAsBadge = true;
        var parser = CreateParser();

        // Act
        var badge = parser.Parse("App", " Busy ").Badge;
        var none = parser.Parse("App", "  ").Badge;

        // Assert
        Assert.NotNull(badge);
        Assert.Null(badge.Count);
        Assert.Equal("Busy", badge.Description);
        Assert.Null(none);
    }

    [Fact]
    public void GivenDefaultSettings_WhenParsingAnUnmatchedOverlay_ThenThereIsNoBadge()
    {
        // Arrange
        var parser = CreateParser();

        // Act
        var badge = parser.Parse("App", "Busy").Badge;

        // Assert
        Assert.Null(badge);
    }

    [Fact]
    public void GivenAnInvalidPattern_WhenParsing_ThenItIsSkipped()
    {
        // Arrange
        _settings.CurrentValue.Detection.BadgePatterns = ["(unclosed", @"(?<count>\d+) pings"];
        var parser = CreateParser();

        // Act
        var badge = parser.Parse("App", "2 pings").Badge;

        // Assert
        Assert.Equal(2, badge?.Count);
    }

    [Fact]
    public void GivenAPatternThatTimesOut_WhenParsing_ThenTheNextPatternIsTried()
    {
        // Arrange
        _settings.CurrentValue.Detection.BadgePatterns = [@"^(a+)+$", @"(?<count>\d+)"];
        var parser = CreateParser();

        // Act
        var badge = parser.Parse("App", new string('a', 40) + "! 3").Badge;

        // Assert
        Assert.Equal(3, badge?.Count);
    }

    [Fact]
    public void GivenChangedPatterns_WhenParsing_ThenTheNewPatternsAreUsed()
    {
        // Arrange
        var parser = CreateParser();
        var before = parser.Parse("App", "2 pings").Badge;
        var cached = parser.Parse("App", "2 pings").Badge;

        // Act
        _settings.Set(new TestSettings().Create(s => s.Detection.BadgePatterns = [@"(?<count>\d+) pings"]));
        var after = parser.Parse("App", "2 pings").Badge;

        // Assert
        Assert.Null(before);
        Assert.Null(cached);
        Assert.Equal(2, after?.Count);
    }

    [Fact]
    public void GivenNoSeparatorAndAnEmptySuffix_WhenParsing_ThenTheWholeNameIsTheAppName()
    {
        // Arrange
        _settings.CurrentValue.Detection.NameSeparator = string.Empty;
        _settings.CurrentValue.Detection.IgnoredNameSuffixes = [string.Empty, " pinned"];
        var parser = CreateParser();

        // Act
        var reading = parser.Parse("Signal - 1 running window pinned", null);

        // Assert
        Assert.Equal("Signal - 1 running window", reading.AppName);
    }

    [Fact]
    public void GivenANullName_WhenParsing_ThenThrows()
    {
        // Arrange
        var parser = CreateParser();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => parser.Parse(null!, null));
    }

    private BadgeTextParser CreateParser() => new(_settings, NullLogger<BadgeTextParser>.Instance);
}
