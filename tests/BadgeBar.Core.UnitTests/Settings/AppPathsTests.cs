using BadgeBar.Core.Settings;

namespace BadgeBar.Core.UnitTests.Settings;

public sealed class AppPathsTests
{
    [Fact]
    public void GivenADataDirectory_WhenCreated_ThenPathsAreUnderIt()
    {
        // Act
        var paths = new AppPaths(@"C:\data\BadgeBar");

        // Assert
        Assert.Equal(@"C:\data\BadgeBar", paths.DataDirectory);
        Assert.Equal(Path.Combine(@"C:\data\BadgeBar", "settings.json"), paths.SettingsFile);
        Assert.Equal(Path.Combine(@"C:\data\BadgeBar", "logs"), paths.LogDirectory);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void GivenABlankDirectory_WhenCreated_ThenThrows(string directory)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new AppPaths(directory));
    }
}
