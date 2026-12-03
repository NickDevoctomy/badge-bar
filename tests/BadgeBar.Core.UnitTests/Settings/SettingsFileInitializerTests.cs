using System.IO.Abstractions.TestingHelpers;
using System.Text.Json;
using System.Text.Json.Serialization;
using BadgeBar.Core.Settings;

namespace BadgeBar.Core.UnitTests.Settings;

public sealed class SettingsFileInitializerTests
{
    private static readonly JsonSerializerOptions ReadOptions = new() { Converters = { new JsonStringEnumConverter() } };

    private readonly MockFileSystem _fileSystem = new();
    private readonly AppPaths _paths = new(@"C:\data\BadgeBar");

    [Fact]
    public void GivenNoSettingsFile_WhenEnsuring_ThenDefaultsAreWritten()
    {
        // Arrange
        var initializer = CreateInitializer();

        // Act
        var written = initializer.EnsureSettingsFile();

        // Assert
        Assert.True(written);
        var json = _fileSystem.File.ReadAllText(_paths.SettingsFile);
        var settings = JsonSerializer.Deserialize<BadgeBarSettings>(json, ReadOptions);
        Assert.NotNull(settings);
        Assert.NotEmpty(settings.Detection.BadgePatterns);
        Assert.Equal(32, settings.Appearance.IconSize);
        Assert.Contains("\"SameAsTaskbar\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public void GivenAnExistingSettingsFile_WhenEnsuring_ThenItIsLeftAlone()
    {
        // Arrange
        _fileSystem.AddFile(_paths.SettingsFile, new MockFileData("{ \"mine\": true }"));
        var initializer = CreateInitializer();

        // Act
        var written = initializer.EnsureSettingsFile();

        // Assert
        Assert.False(written);
        Assert.Equal("{ \"mine\": true }", _fileSystem.File.ReadAllText(_paths.SettingsFile));
    }

    private SettingsFileInitializer CreateInitializer() => new(_fileSystem, _paths, new SettingsDefaults());
}
