using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media.Animation;

namespace BadgeBar.Views;

/// <summary>
/// Attached properties that make an element's opacity "breathe" between two values forever.
/// </summary>
/// <remarks>
/// Storyboards inside templates cannot take bindings, so the per-item period, range and phase
/// are applied from code. The animation restarts whenever one of them changes.
/// </remarks>
[ExcludeFromCodeCoverage(Justification = "WPF animation plumbing; verified visually.")]
public static class BreathingGlow
{
    /// <summary>Identifies the Period attached property.</summary>
    public static readonly DependencyProperty PeriodProperty = DependencyProperty.RegisterAttached(
        "Period", typeof(TimeSpan), typeof(BreathingGlow), new PropertyMetadata(TimeSpan.Zero, OnChanged));

    /// <summary>Identifies the Phase attached property.</summary>
    public static readonly DependencyProperty PhaseProperty = DependencyProperty.RegisterAttached(
        "Phase", typeof(TimeSpan), typeof(BreathingGlow), new PropertyMetadata(TimeSpan.Zero, OnChanged));

    /// <summary>Identifies the MinOpacity attached property.</summary>
    public static readonly DependencyProperty MinOpacityProperty = DependencyProperty.RegisterAttached(
        "MinOpacity", typeof(double), typeof(BreathingGlow), new PropertyMetadata(0.3, OnChanged));

    /// <summary>Identifies the MaxOpacity attached property.</summary>
    public static readonly DependencyProperty MaxOpacityProperty = DependencyProperty.RegisterAttached(
        "MaxOpacity", typeof(double), typeof(BreathingGlow), new PropertyMetadata(0.7, OnChanged));

    /// <summary>Gets the breathing period.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The period.</returns>
    public static TimeSpan GetPeriod(DependencyObject element) => (TimeSpan)element.GetValue(PeriodProperty);

    /// <summary>Sets the breathing period; zero turns breathing off.</summary>
    /// <param name="element">The element.</param>
    /// <param name="value">The period.</param>
    public static void SetPeriod(DependencyObject element, TimeSpan value) => element.SetValue(PeriodProperty, value);

    /// <summary>Gets how far into the cycle breathing starts.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The phase.</returns>
    public static TimeSpan GetPhase(DependencyObject element) => (TimeSpan)element.GetValue(PhaseProperty);

    /// <summary>Sets how far into the cycle breathing starts.</summary>
    /// <param name="element">The element.</param>
    /// <param name="value">The phase.</param>
    public static void SetPhase(DependencyObject element, TimeSpan value) => element.SetValue(PhaseProperty, value);

    /// <summary>Gets the lowest opacity.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The opacity.</returns>
    public static double GetMinOpacity(DependencyObject element) => (double)element.GetValue(MinOpacityProperty);

    /// <summary>Sets the lowest opacity.</summary>
    /// <param name="element">The element.</param>
    /// <param name="value">The opacity.</param>
    public static void SetMinOpacity(DependencyObject element, double value) => element.SetValue(MinOpacityProperty, value);

    /// <summary>Gets the highest opacity.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The opacity.</returns>
    public static double GetMaxOpacity(DependencyObject element) => (double)element.GetValue(MaxOpacityProperty);

    /// <summary>Sets the highest opacity.</summary>
    /// <param name="element">The element.</param>
    /// <param name="value">The opacity.</param>
    public static void SetMaxOpacity(DependencyObject element, double value) => element.SetValue(MaxOpacityProperty, value);

    private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not UIElement element)
        {
            return;
        }

        var period = GetPeriod(element);
        if (period <= TimeSpan.Zero)
        {
            element.BeginAnimation(UIElement.OpacityProperty, null);
            return;
        }

        var halfPeriod = TimeSpan.FromTicks(period.Ticks / 2);
        var animation = new DoubleAnimation(GetMinOpacity(element), GetMaxOpacity(element), new Duration(halfPeriod))
        {
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut },

            // A negative begin time starts the animation part-way through its cycle.
            BeginTime = -TimeSpan.FromTicks(GetPhase(element).Ticks % period.Ticks),
        };
        animation.Freeze();
        element.BeginAnimation(UIElement.OpacityProperty, animation);
    }
}
