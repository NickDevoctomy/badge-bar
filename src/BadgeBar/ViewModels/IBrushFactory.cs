using System.Windows.Media;

namespace BadgeBar.ViewModels;

/// <summary>
/// Turns colour strings from the settings file into brushes.
/// </summary>
public interface IBrushFactory
{
    /// <summary>Creates a solid brush.</summary>
    /// <param name="color">A colour such as <c>#RRGGBB</c>, <c>#AARRGGBB</c> or a named colour.</param>
    /// <param name="fallback">The colour to use when <paramref name="color"/> cannot be parsed.</param>
    /// <returns>A frozen brush.</returns>
    Brush CreateSolid(string? color, Color fallback);

    /// <summary>Creates a soft radial glow that fades to transparent at its edge.</summary>
    /// <param name="color">The glow's centre colour.</param>
    /// <param name="fallback">The colour to use when <paramref name="color"/> cannot be parsed.</param>
    /// <returns>A frozen brush.</returns>
    Brush CreateGlow(string? color, Color fallback);
}
