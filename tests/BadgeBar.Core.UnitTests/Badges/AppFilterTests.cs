using BadgeBar.Core.Badges;
using BadgeBar.UnitTests.TestDoubles;

namespace BadgeBar.Core.UnitTests.Badges;

public sealed class AppFilterTests
{
    [Fact]
    public void GivenEmptyLists_WhenFiltering_ThenEveryAppIsAllowed()
    {
        // Arrange
        var filter = new AppFilter(new TestSettings().Monitor());

        // Act
        var allowed = filter.IsAllowed("Some.App", "Some App");

        // Assert
        Assert.True(allowed);
    }

    [Theory]
    [InlineData("SIGNAL")]
    [InlineData("org.whispersystems.signal-desktop")]
    public void GivenADenyListEntry_WhenFiltering_ThenItMatchesByNameOrId(string entry)
    {
        // Arrange
        var filter = new AppFilter(new TestSettings().Monitor(s => s.Detection.DenyList = [entry]));

        // Act
        var signal = filter.IsAllowed("org.whispersystems.signal-desktop", "Signal");
        var other = filter.IsAllowed("Other.App", "Other");

        // Assert
        Assert.False(signal);
        Assert.True(other);
    }

    [Theory]
    [InlineData("outlook (classic)")]
    [InlineData("Microsoft.Office.OUTLOOK.EXE.15")]
    public void GivenAnAllowListEntry_WhenFiltering_ThenOnlyMatchingAppsAreAllowed(string entry)
    {
        // Arrange
        var filter = new AppFilter(new TestSettings().Monitor(s => s.Detection.AllowList = [entry]));

        // Act
        var outlook = filter.IsAllowed("Microsoft.Office.OUTLOOK.EXE.15", "Outlook (classic)");
        var other = filter.IsAllowed("Other.App", "Other");

        // Assert
        Assert.True(outlook);
        Assert.False(other);
    }

    [Fact]
    public void GivenAnAppOnBothLists_WhenFiltering_ThenDenyWins()
    {
        // Arrange
        var filter = new AppFilter(new TestSettings().Monitor(s =>
        {
            s.Detection.AllowList = ["Signal"];
            s.Detection.DenyList = ["Signal"];
        }));

        // Act
        var allowed = filter.IsAllowed("id", "Signal");

        // Assert
        Assert.False(allowed);
    }
}
