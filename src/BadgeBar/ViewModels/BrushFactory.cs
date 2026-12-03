using System.Windows.Media;

namespace BadgeBar.ViewModels;

/// <summary>
/// Default <see cref="IBrushFactory"/>.
/// </summary>
public sealed class BrushFactory : IBrushFactory
{
    /// <inheritdoc />
    public Brush CreateSolid(string? color, Color fallback)
    {
        var brush = new SolidColorBrush(Parse(color, fallback));
        brush.Freeze();
        return brush;
    }

    /// <inheritdoc />
    public Brush CreateGlow(string? color, Color fallback)
    {
        var centre = Parse(color, fallback);
        var brush = new RadialGradientBrush(
        [
            new GradientStop(centre, 0),
            new GradientStop(Color.FromArgb((byte)(centre.A / 3), centre.R, centre.G, centre.B), 0.55),
            new GradientStop(Color.FromArgb(0, centre.R, centre.G, centre.B), 1),
        ]);
        brush.Freeze();
        return brush;
    }

    private static Color Parse(string? color, Color fallback)
    {
        if (string.IsNullOrWhiteSpace(color))
        {
            return fallback;
        }

        try
        {
            return (Color)ColorConverter.ConvertFromString(color);
        }
        catch (FormatException)
        {
            return fallback;
        }
    }
}
