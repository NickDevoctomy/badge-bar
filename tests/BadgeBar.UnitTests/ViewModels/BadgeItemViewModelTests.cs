using System.Windows.Media;
using BadgeBar.Core.Badges;
using BadgeBar.UnitTests.TestDoubles;
using BadgeBar.ViewModels;
using Microsoft.Extensions.Time.Testing;

namespace BadgeBar.UnitTests.ViewModels;

public sealed class BadgeItemViewModelTests
{
    private readonly IAppActivator _activator = Substitute.For<IAppActivator>();
    private readonly FakeTimeProvider _time = new();

    [Fact]
    public void GivenABadgeAndIcon_WhenCreated_ThenTheyAreExposed()
    {
        // Arrange
        var icon = new DrawingImage();

        // Act
        using var item = CreateItem(new TaskbarBadge("signal", "Signal", 3, "3 unread messages"), icon);

        // Assert
        Assert.Equal("signal", item.AppId);
        Assert.Equal("Signal", item.AppName);
        Assert.Equal(3, item.Count);
        Assert.Equal("3 unread messages", item.Description);
        Assert.Same(icon, item.Icon);
        Assert.True(item.HasIcon);
        Assert.Equal(TimeSpan.FromSeconds(1), item.GlowPhase);
        Assert.Equal("Signal — 3 unread messages", item.Tooltip);
        Assert.False(item.IsLeaving);
        Assert.False(item.IsPulsing);
    }

    [Fact]
    public void GivenNoBadge_WhenCreated_ThenThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new BadgeItemViewModel(null!, null, TimeSpan.Zero, _activator, _time, new InlineDispatcher()));
    }

    [Theory]
    [InlineData(null, "", false)]
    [InlineData(1, "1", true)]
    [InlineData(99, "99", true)]
    [InlineData(100, "99+", true)]
    public void GivenACount_WhenFormattingTheBubble_ThenLargeCountsAreCapped(int? count, string expected, bool hasCount)
    {
        // Arrange
        using var item = CreateItem(new TaskbarBadge("a", "App", count, "d"));

        // Act
        var text = item.CountText;

        // Assert
        Assert.Equal(expected, text);
        Assert.Equal(hasCount, item.HasCount);
    }

    [Theory]
    [InlineData("signal", "S")]
    [InlineData("(classic) outlook", "C")]
    [InlineData("7zip", "7")]
    [InlineData("--", "?")]
    public void GivenAnAppName_WhenReadingTheMonogram_ThenItIsTheFirstLetterOrDigit(string appName, string expected)
    {
        // Arrange
        using var item = CreateItem(new TaskbarBadge("a", appName, 1, "d"));

        // Act
        var monogram = item.Monogram;

        // Assert
        Assert.Equal(expected, monogram);
        Assert.False(item.HasIcon);
    }

    [Fact]
    public void GivenARisingCount_WhenUpdating_ThenTheBubblePulsesUntilThePulseEnds()
    {
        // Arrange
        using var item = CreateItem(new TaskbarBadge("a", "App", 1, "1 new"));

        // Act
        var changed = item.Update(new TaskbarBadge("a", "App", 2, "2 new"));
        var pulsingAtFirst = item.IsPulsing;
        _time.Advance(BadgeItemViewModel.PulseDuration);

        // Assert
        Assert.True(changed);
        Assert.True(pulsingAtFirst);
        Assert.False(item.IsPulsing);
        Assert.Equal(2, item.Count);
        Assert.Equal("2 new", item.Description);
    }

    [Fact]
    public void GivenAPulseInProgress_WhenTheCountRisesAgain_ThenThePulseRestarts()
    {
        // Arrange
        using var item = CreateItem(new TaskbarBadge("a", "App", 1, "1 new"));
        var pulses = new List<bool>();
        item.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(BadgeItemViewModel.IsPulsing))
            {
                pulses.Add(item.IsPulsing);
            }
        };
        item.Update(new TaskbarBadge("a", "App", 2, "2 new"));
        _time.Advance(TimeSpan.FromMilliseconds(500));

        // Act
        item.Update(new TaskbarBadge("a", "App", 3, "3 new"));
        _time.Advance(TimeSpan.FromMilliseconds(500));

        // Assert
        Assert.True(item.IsPulsing);
        Assert.Equal([true, false, true], pulses);
    }

    [Theory]
    [InlineData(5, 3)]
    [InlineData(null, 3)]
    [InlineData(3, null)]
    public void GivenACountThatDoesNotRise_WhenUpdating_ThenItChangesWithoutPulsing(int? from, int? to)
    {
        // Arrange
        using var item = CreateItem(new TaskbarBadge("a", "App", from, "d"));

        // Act
        var changed = item.Update(new TaskbarBadge("a", "App", to, "d"));

        // Assert
        Assert.True(changed);
        Assert.False(item.IsPulsing);
    }

    [Fact]
    public void GivenTheSameCount_WhenUpdating_ThenNoChangeIsReportedButTextIsRefreshed()
    {
        // Arrange
        using var item = CreateItem(new TaskbarBadge("a", "App", 3, "d"));

        // Act
        var changed = item.Update(new TaskbarBadge("a", "App Renamed", 3, "other text"));

        // Assert
        Assert.False(changed);
        Assert.Equal("App Renamed", item.AppName);
    }

    [Fact]
    public void GivenALeavingItem_WhenUpdating_ThenItComesBack()
    {
        // Arrange
        using var item = CreateItem(new TaskbarBadge("a", "App", 3, "d"));
        item.BeginLeave();
        var leaving = item.IsLeaving;

        // Act
        var changed = item.Update(new TaskbarBadge("a", "App", 3, "d"));

        // Assert
        Assert.True(leaving);
        Assert.True(changed);
        Assert.False(item.IsLeaving);
    }

    [Fact]
    public void GivenNoBadge_WhenUpdating_ThenThrows()
    {
        // Arrange
        using var item = CreateItem(new TaskbarBadge("a", "App", 3, "d"));

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => item.Update(null!));
    }

    [Fact]
    public void GivenANewAppName_WhenUpdating_ThenDependentPropertiesAreRaised()
    {
        // Arrange
        using var item = CreateItem(new TaskbarBadge("a", "App", 3, "d"));
        var raised = new List<string?>();
        item.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        // Act
        item.Update(new TaskbarBadge("a", "Other", 3, "d"));

        // Assert
        Assert.Contains(nameof(BadgeItemViewModel.Monogram), raised);
        Assert.Contains(nameof(BadgeItemViewModel.Tooltip), raised);
    }

    [Fact]
    public async Task GivenAnItem_WhenActivated_ThenTheAppIsActivated()
    {
        // Arrange
        using var item = CreateItem(new TaskbarBadge("signal", "Signal", 3, "d"));

        // Act
        await item.ActivateCommand.ExecuteAsync(null);

        // Assert
        await _activator.Received(1).ActivateAsync("signal", Arg.Any<CancellationToken>());
    }

    [Fact]
    public void GivenAPulseInProgress_WhenDisposed_ThenThePulseIsNotReset()
    {
        // Arrange
        var item = CreateItem(new TaskbarBadge("a", "App", 1, "d"));
        item.Update(new TaskbarBadge("a", "App", 2, "d"));

        // Act
        item.Dispose();
        _time.Advance(TimeSpan.FromSeconds(5));

        // Assert
        Assert.True(item.IsPulsing);
    }

    private BadgeItemViewModel CreateItem(TaskbarBadge badge, ImageSource? icon = null) =>
        new(badge, icon, TimeSpan.FromSeconds(1), _activator, _time, new InlineDispatcher());
}
