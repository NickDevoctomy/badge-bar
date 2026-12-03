using BadgeBar.Core.Settings;

namespace BadgeBar.ViewModels;

/// <summary>
/// A choice in the Settings dialog's bar position list.
/// </summary>
/// <param name="Value">The setting value.</param>
/// <param name="Label">The text shown for it.</param>
public sealed record BarPositionOption(BarPosition Value, string Label);
