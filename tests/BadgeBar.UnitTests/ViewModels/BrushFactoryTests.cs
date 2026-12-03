using System.Windows.Media;
using BadgeBar.ViewModels;

namespace BadgeBar.UnitTests.ViewModels;

public sealed class BrushFactoryTests
{
    private static readonly Color Fallback = Colors.Magenta;

    private readonly BrushFactory _factory = new();

    [Theory]
    [InlineData("#FF102030", 0xFF, 0x10, 0x20, 0x30)]
    [InlineData("#102030", 0xFF, 0x10, 0x20, 0x30)]
    [InlineData("#80102030", 0x80, 0x10, 0x20, 0x30)]
    [InlineData("Red", 0xFF, 0xFF, 0x00, 0x00)]
    public void GivenAValidColour_WhenCreatingASolidBrush_ThenItUsesThatColour(string value, byte a, byte r, byte g, byte b)
    {
        // Act
        var brush = Assert.IsType<SolidColorBrush>(_factory.CreateSolid(value, Fallback));

        // Assert
        Assert.Equal(Color.FromArgb(a, r, g, b), brush.Color);
        Assert.True(brush.IsFrozen);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("not a colour")]
    public void GivenAnInvalidColour_WhenCreatingASolidBrush_ThenTheFallbackIsUsed(string? value)
    {
        // Act
        var brush = Assert.IsType<SolidColorBrush>(_factory.CreateSolid(value, Fallback));

        // Assert
        Assert.Equal(Fallback, brush.Color);
    }

    [Fact]
    public void GivenAValidColour_WhenCreatingAGlow_ThenItFadesToTransparent()
    {
        // Act
        var brush = Assert.IsType<RadialGradientBrush>(_factory.CreateGlow("#FF4FA3FF", Fallback));

        // Assert
        Assert.True(brush.IsFrozen);
        Assert.Equal(Color.FromArgb(0xFF, 0x4F, 0xA3, 0xFF), brush.GradientStops[0].Color);
        Assert.Equal(0x55, brush.GradientStops[1].Color.A);
        Assert.Equal(0, brush.GradientStops[2].Color.A);
    }

    [Fact]
    public void GivenAnInvalidColour_WhenCreatingAGlow_ThenTheFallbackIsUsed()
    {
        // Act
        var brush = Assert.IsType<RadialGradientBrush>(_factory.CreateGlow("nope", Fallback));

        // Assert
        Assert.Equal(Fallback, brush.GradientStops[0].Color);
    }
}
