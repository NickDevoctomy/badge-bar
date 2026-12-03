using BadgeBar.Core.Presentation;
using BadgeBar.Core.Settings;
using BadgeBar.UnitTests.TestDoubles;
using Microsoft.Extensions.Time.Testing;

namespace BadgeBar.Core.UnitTests.Presentation;

public sealed class DimControllerTests
{
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor(s => s.Appearance.DimAfterSeconds = 30);
    private readonly FakeTimeProvider _time = new();
    private readonly List<bool> _raised = [];

    [Fact]
    public void GivenAStartedController_WhenTheQuietPeriodPasses_ThenTheBarDims()
    {
        // Arrange
        using var dim = CreateController();
        dim.Start();

        // Act
        _time.Advance(TimeSpan.FromSeconds(29));
        var beforeTimeout = dim.IsDimmed;
        _time.Advance(TimeSpan.FromSeconds(1));

        // Assert
        Assert.False(beforeTimeout);
        Assert.True(dim.IsDimmed);
        Assert.Equal([true], _raised);
    }

    [Fact]
    public void GivenADimmedBar_WhenActivityIsReported_ThenItBrightensAndTheCountdownRestarts()
    {
        // Arrange
        using var dim = CreateController();
        dim.Start();
        _time.Advance(TimeSpan.FromSeconds(30));

        // Act
        dim.NotifyActivity();
        var afterActivity = dim.IsDimmed;
        _time.Advance(TimeSpan.FromSeconds(29));
        dim.NotifyActivity();
        _time.Advance(TimeSpan.FromSeconds(29));

        // Assert
        Assert.False(afterActivity);
        Assert.False(dim.IsDimmed);
        Assert.Equal([true, false], _raised);
    }

    [Fact]
    public void GivenDimmingIsOff_WhenTimePasses_ThenTheBarNeverDims()
    {
        // Arrange
        _settings.CurrentValue.Appearance.DimAfterSeconds = 0;
        using var dim = CreateController();
        dim.Start();

        // Act
        _time.Advance(TimeSpan.FromHours(1));

        // Assert
        Assert.False(dim.IsDimmed);
        Assert.Empty(_raised);
    }

    [Fact]
    public void GivenNoSubscribers_WhenTheQuietPeriodPasses_ThenTheBarStillDims()
    {
        // Arrange
        using var dim = new DimController(_settings, _time, new InlineDispatcher());
        dim.Start();

        // Act
        _time.Advance(TimeSpan.FromSeconds(30));

        // Assert
        Assert.True(dim.IsDimmed);
    }

    [Fact]
    public void GivenAStartedController_WhenDisposed_ThenTheCountdownStops()
    {
        // Arrange
        var dim = CreateController();
        dim.Start();

        // Act
        dim.Dispose();
        _time.Advance(TimeSpan.FromMinutes(5));

        // Assert
        Assert.False(dim.IsDimmed);
    }

    [Fact]
    public void GivenAnUnstartedController_WhenDisposed_ThenNothingFails()
    {
        // Arrange
        var dim = CreateController();

        // Act
        var exception = Record.Exception(dim.Dispose);

        // Assert
        Assert.Null(exception);
    }

    private DimController CreateController()
    {
        var dim = new DimController(_settings, _time, new InlineDispatcher());
        dim.Changed += (_, e) => _raised.Add(e.Value);
        return dim;
    }
}
