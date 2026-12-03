using BadgeBar.Core.Badges;
using BadgeBar.UnitTests.TestDoubles;

namespace BadgeBar.Core.UnitTests.Badges;

public sealed class AppIdResolverTests
{
    [Theory]
    [InlineData("Appid: Microsoft.Office.OUTLOOK.EXE.15", "Microsoft.Office.OUTLOOK.EXE.15")]
    [InlineData("appid: MSEdge", "MSEdge")]
    [InlineData("Some.App", "Some.App")]
    [InlineData("Appid:  padded ", "padded")]
    [InlineData("", "Fallback")]
    [InlineData("Appid: ", "Fallback")]
    public void GivenAnAutomationId_WhenResolving_ThenThePrefixIsStrippedOrTheNameIsUsed(string automationId, string expected)
    {
        // Arrange
        var resolver = new AppIdResolver(new TestSettings().Monitor());

        // Act
        var appId = resolver.Resolve(automationId, "Fallback");

        // Assert
        Assert.Equal(expected, appId);
    }

    [Fact]
    public void GivenNoPrefixConfigured_WhenResolving_ThenTheIdIsKeptAsIs()
    {
        // Arrange
        var resolver = new AppIdResolver(new TestSettings().Monitor(s => s.Detection.AppIdPrefix = string.Empty));

        // Act
        var appId = resolver.Resolve("Appid: X", "Fallback");

        // Assert
        Assert.Equal("Appid: X", appId);
    }
}
