using System.IO.Abstractions.TestingHelpers;
using System.Text.Json.Nodes;
using BadgeBar.Core.Settings;

namespace BadgeBar.Core.UnitTests.Settings;

public sealed class SettingsWriterTests
{
    private readonly MockFileSystem _fileSystem = new();
    private readonly AppPaths _paths = new(@"C:\data\BadgeBar");

    [Fact]
    public void GivenAnExistingFile_WhenWriting_ThenOnlyTheGivenValuesChange()
    {
        // Arrange
        _fileSystem.AddFile(_paths.SettingsFile, new MockFileData("""
            {
              "Appearance": { "IconSize": 40, "BarPosition": "SameAsTaskbar" },
              "Behavior": { "LogLevel": "Debug" },
            }
            """));

        // Act
        CreateWriter().Write(
        [
            new SettingValue("Appearance", "BarPosition", JsonValue.Create("Top")),
            new SettingValue("Behavior", "HideWhenTaskbarShown", JsonValue.Create(false)),
        ]);

        // Assert
        var root = ReadFile();
        Assert.Equal(40, root["Appearance"]!["IconSize"]!.GetValue<int>());
        Assert.Equal("Top", root["Appearance"]!["BarPosition"]!.GetValue<string>());
        Assert.Equal("Debug", root["Behavior"]!["LogLevel"]!.GetValue<string>());
        Assert.False(root["Behavior"]!["HideWhenTaskbarShown"]!.GetValue<bool>());
    }

    [Fact]
    public void GivenDifferentlyCasedNames_WhenWriting_ThenTheExistingKeysAreUpdated()
    {
        // Arrange
        _fileSystem.AddFile(_paths.SettingsFile, new MockFileData("""{ "behavior": { "hidewhentaskbarshown": true } }"""));

        // Act
        CreateWriter().Write([new SettingValue("Behavior", "HideWhenTaskbarShown", JsonValue.Create(false))]);

        // Assert
        var root = ReadFile();
        Assert.Single(root);
        Assert.False(root["behavior"]!["hidewhentaskbarshown"]!.GetValue<bool>());
    }

    [Fact]
    public void GivenASectionThatIsNotAnObject_WhenWriting_ThenItIsReplaced()
    {
        // Arrange
        _fileSystem.AddFile(_paths.SettingsFile, new MockFileData("""{ "Behavior": 5 }"""));

        // Act
        CreateWriter().Write([new SettingValue("Behavior", "HideWhenTaskbarShown", JsonValue.Create(true))]);

        // Assert
        Assert.True(ReadFile()["Behavior"]!["HideWhenTaskbarShown"]!.GetValue<bool>());
    }

    [Fact]
    public void GivenANullValue_WhenWriting_ThenNullIsWritten()
    {
        // Act
        CreateWriter().Write([new SettingValue("Appearance", "GlowColor", null)]);

        // Assert
        Assert.Null(ReadFile()["Appearance"]!["GlowColor"]);
    }

    [Theory]
    [InlineData(false, "")]
    [InlineData(true, "")]
    [InlineData(true, "   ")]
    public void GivenNoOrEmptyFile_WhenWriting_ThenANewFileIsCreated(bool exists, string content)
    {
        // Arrange
        if (exists)
        {
            _fileSystem.AddFile(_paths.SettingsFile, new MockFileData(content));
        }

        // Act
        CreateWriter().Write([new SettingValue("Appearance", "BarPosition", JsonValue.Create("Left"))]);

        // Assert
        Assert.Equal("Left", ReadFile()["Appearance"]!["BarPosition"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("[1, 2]")]
    [InlineData("{ not json")]
    public void GivenAFileThatIsNotAJsonObject_WhenWriting_ThenThrowsAndLeavesItAlone(string content)
    {
        // Arrange
        _fileSystem.AddFile(_paths.SettingsFile, new MockFileData(content));

        // Act & Assert
        Assert.Throws<InvalidDataException>(() => CreateWriter().Write([new SettingValue("Behavior", "LogLevel", JsonValue.Create("Debug"))]));
        Assert.Equal(content, _fileSystem.File.ReadAllText(_paths.SettingsFile));
    }

    [Fact]
    public void GivenNullValues_WhenWriting_ThenThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => CreateWriter().Write(null!));
    }

    private SettingsWriter CreateWriter() => new(_fileSystem, _paths);

    private JsonObject ReadFile() => JsonNode.Parse(_fileSystem.File.ReadAllText(_paths.SettingsFile))!.AsObject();
}
