using BadgeBar.Core.Geometry;
using BadgeBar.Core.Presentation;
using BadgeBar.Core.Settings;
using BadgeBar.UnitTests.TestDoubles;
using Microsoft.Extensions.Time.Testing;

namespace BadgeBar.Core.UnitTests.Presentation;

public sealed class PixelShiftControllerTests
{
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor(s =>
    {
        s.Appearance.PixelShiftAmount = 3;
        s.Appearance.PixelShiftPeriodMinutes = 6;
        s.Appearance.PixelShiftStepSeconds = 10;
    });

    private readonly FakeTimeProvider _time = new();

    [Fact]
    public void GivenAStartedController_WhenAQuarterCyclePasses_ThenTheOffsetFollowsTheLissajousPath()
    {
        // Arrange
        using var shift = CreateController();
        var raised = new List<PixelPoint>();
        shift.Changed += (_, e) => raised.Add(e.Value);
        shift.Start();
        var initial = shift.Offset;

        // Act
        _time.Advance(TimeSpan.FromSeconds(90));

        // Assert
        var expectedY = (int)Math.Round(3 * Math.Sin(Math.PI / 2 / 1.618033988749895));
        Assert.Equal(default, initial);
        Assert.Equal(new PixelPoint(3, expectedY), shift.Offset);
        Assert.Equal(shift.Offset, raised[^1]);
    }

    [Fact]
    public void GivenAStartedController_WhenManyStepsPass_ThenTheOffsetStaysWithinTheAmount()
    {
        // Arrange
        using var shift = CreateController();
        shift.Start();
        var offsets = new List<PixelPoint>();

        // Act
        for (var i = 0; i < 200; i++)
        {
            _time.Advance(TimeSpan.FromSeconds(10));
            offsets.Add(shift.Offset);
        }

        // Assert
        Assert.All(offsets, o => Assert.InRange(o.X, -3, 3));
        Assert.All(offsets, o => Assert.InRange(o.Y, -3, 3));
    }

    [Fact]
    public void GivenAZeroAmount_WhenTimePasses_ThenTheBarNeverMoves()
    {
        // Arrange
        _settings.CurrentValue.Appearance.PixelShiftAmount = 0;
        using var shift = CreateController();
        var raised = 0;
        shift.Changed += (_, _) => raised++;
        shift.Start();

        // Act
        _time.Advance(TimeSpan.FromMinutes(10));

        // Assert
        Assert.Equal(0, raised);
    }

    [Fact]
    public void GivenAStartedController_WhenStartedAgain_ThenTheScheduleIsUnchanged()
    {
        // Arrange
        using var shift = CreateController();
        var raised = 0;
        shift.Changed += (_, _) => raised++;
        shift.Start();
        _time.Advance(TimeSpan.FromSeconds(5));

        // Act
        shift.Start();
        _time.Advance(TimeSpan.FromSeconds(5));

        // Assert
        Assert.Equal(1, raised);
    }

    [Fact]
    public void GivenAStartedController_WhenDisposed_ThenTheBarStopsDrifting()
    {
        // Arrange
        var shift = CreateController();
        shift.Start();

        // Act
        shift.Dispose();
        _time.Advance(TimeSpan.FromMinutes(2));

        // Assert
        Assert.Equal(default, shift.Offset);
    }

    [Fact]
    public void GivenAnUnstartedController_WhenDisposed_ThenNothingFails()
    {
        // Arrange
        var shift = CreateController();

        // Act
        var exception = Record.Exception(shift.Dispose);

        // Assert
        Assert.Null(exception);
    }

    private PixelShiftController CreateController() => new(_settings, _time, new InlineDispatcher());
}
