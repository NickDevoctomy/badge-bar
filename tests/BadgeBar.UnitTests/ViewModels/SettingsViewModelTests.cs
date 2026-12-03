using System.IO;
using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using BadgeBar.UnitTests.TestDoubles;
using BadgeBar.ViewModels;

namespace BadgeBar.UnitTests.ViewModels;

public sealed class SettingsViewModelTests
{
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor(s =>
    {
        s.Appearance.BarPosition = BarPosition.Left;
        s.Behavior.HideWhenTaskbarShown = false;
        s.Behavior.LaunchAtLogin = false;
    });

    private readonly ISettingsWriter _writer = Substitute.For<ISettingsWriter>();
    private readonly IShellLauncher _shell = Substitute.For<IShellLauncher>();
    private readonly AppPaths _paths = new(@"C:\data\BadgeBar");

    [Fact]
    public void GivenCurrentSettings_WhenOpened_ThenTheyAreShown()
    {
        // Act
        var dialog = CreateDialog();

        // Assert
        Assert.Equal(BarPosition.Left, dialog.SelectedPosition);
        Assert.False(dialog.HideWhenTaskbarShown);
        Assert.False(dialog.StartWithWindows);
        Assert.Equal(_paths.SettingsFile, dialog.SettingsFilePath);
        Assert.Null(dialog.ErrorMessage);
    }

    [Fact]
    public void GivenTheDialog_WhenListingPositions_ThenEveryPositionIsOfferedOnce()
    {
        // Arrange
        var dialog = CreateDialog();

        // Act
        var values = dialog.PositionOptions.Select(o => o.Value);

        // Assert
        Assert.Equal(Enum.GetValues<BarPosition>(), values);
        Assert.All(dialog.PositionOptions, o => Assert.False(string.IsNullOrWhiteSpace(o.Label)));
    }

    [Fact]
    public void GivenChangedValues_WhenSaved_ThenTheyAreWrittenAndTheDialogCloses()
    {
        // Arrange
        var dialog = CreateDialog();
        var closed = 0;
        dialog.CloseRequested += (_, _) => closed++;
        IReadOnlyList<SettingValue>? written = null;
        _writer.When(w => w.Write(Arg.Any<IEnumerable<SettingValue>>())).Do(call => written = [.. call.Arg<IEnumerable<SettingValue>>()]);
        dialog.SelectedPosition = BarPosition.Top;
        dialog.HideWhenTaskbarShown = true;
        dialog.StartWithWindows = true;

        // Act
        dialog.SaveCommand.Execute(null);

        // Assert
        Assert.NotNull(written);
        Assert.Collection(
            written,
            v =>
            {
                Assert.Equal(("Appearance", "BarPosition"), (v.Section, v.Name));
                Assert.Equal("Top", v.Value!.GetValue<string>());
            },
            v =>
            {
                Assert.Equal(("Behavior", "HideWhenTaskbarShown"), (v.Section, v.Name));
                Assert.True(v.Value!.GetValue<bool>());
            },
            v =>
            {
                Assert.Equal(("Behavior", "LaunchAtLogin"), (v.Section, v.Name));
                Assert.True(v.Value!.GetValue<bool>());
            });
        Assert.Equal(1, closed);
    }

    [Theory]
    [InlineData(typeof(IOException))]
    [InlineData(typeof(UnauthorizedAccessException))]
    [InlineData(typeof(InvalidDataException))]
    public void GivenTheFileCannotBeWritten_WhenSaved_ThenTheErrorIsShownAndTheDialogStaysOpen(Type exceptionType)
    {
        // Arrange
        var dialog = CreateDialog();
        var closed = 0;
        dialog.CloseRequested += (_, _) => closed++;
        _writer.When(w => w.Write(Arg.Any<IEnumerable<SettingValue>>()))
            .Do(_ => throw (Exception)Activator.CreateInstance(exceptionType, "disk says no")!);

        // Act
        dialog.SaveCommand.Execute(null);

        // Assert
        Assert.Equal("Couldn't save the settings: disk says no", dialog.ErrorMessage);
        Assert.Equal(0, closed);
    }

    [Fact]
    public void GivenAnEarlierError_WhenSavedSuccessfully_ThenTheErrorIsCleared()
    {
        // Arrange
        var dialog = CreateDialog();
        var attempts = 0;
        _writer.When(w => w.Write(Arg.Any<IEnumerable<SettingValue>>())).Do(_ =>
        {
            if (attempts++ == 0)
            {
                throw new IOException("locked");
            }
        });
        dialog.SaveCommand.Execute(null);

        // Act
        dialog.SaveCommand.Execute(null);

        // Assert
        Assert.Null(dialog.ErrorMessage);
    }

    [Fact]
    public void GivenNoSubscribers_WhenSavedOrCancelled_ThenNothingFails()
    {
        // Arrange
        var dialog = CreateDialog();

        // Act
        var exception = Record.Exception(() =>
        {
            dialog.SaveCommand.Execute(null);
            dialog.CancelCommand.Execute(null);
        });

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void GivenChangedValues_WhenCancelled_ThenNothingIsWrittenAndTheDialogCloses()
    {
        // Arrange
        var dialog = CreateDialog();
        var closed = 0;
        dialog.CloseRequested += (_, _) => closed++;
        dialog.SelectedPosition = BarPosition.Right;

        // Act
        dialog.CancelCommand.Execute(null);

        // Assert
        _writer.DidNotReceiveWithAnyArgs().Write(default!);
        Assert.Equal(1, closed);
    }

    [Fact]
    public void GivenTheDialog_WhenOpeningTheSettingsFile_ThenItIsOpenedInTheShell()
    {
        // Arrange
        var dialog = CreateDialog();

        // Act
        dialog.OpenSettingsFileCommand.Execute(null);

        // Assert
        _shell.Received(1).Open(_paths.SettingsFile);
    }

    [Fact]
    public void GivenNoSettings_WhenCreated_ThenThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new SettingsViewModel(null!, _writer, _shell, _paths));
    }

    private SettingsViewModel CreateDialog() => new(_settings, _writer, _shell, _paths);
}
