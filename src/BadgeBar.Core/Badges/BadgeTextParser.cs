using System.Globalization;
using System.Text.RegularExpressions;
using BadgeBar.Core.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Badges;

/// <summary>
/// Parses taskbar button text using the configurable badge patterns.
/// </summary>
/// <remarks>
/// The overlay icon description (for example Outlook's <c>"You have new unread email messages."</c>)
/// is checked first, then the status part of the button name. A matched count of zero means
/// "no badge" (Signal reports <c>"0 Unread Notifications"</c>).
/// </remarks>
public sealed partial class BadgeTextParser : IBadgeTextParser
{
    private static readonly TimeSpan MatchTimeout = TimeSpan.FromMilliseconds(100);

    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly ILogger<BadgeTextParser> _logger;
    private CompiledPatterns? _compiled;

    /// <summary>
    /// Initializes a new instance of the <see cref="BadgeTextParser"/> class.
    /// </summary>
    /// <param name="settings">The current settings.</param>
    /// <param name="logger">The logger.</param>
    public BadgeTextParser(IOptionsMonitor<BadgeBarSettings> settings, ILogger<BadgeTextParser> logger)
    {
        _settings = settings;
        _logger = logger;
    }

    /// <inheritdoc />
    public ButtonReading Parse(string name, string? overlayDescription)
    {
        ArgumentNullException.ThrowIfNull(name);

        var detection = _settings.CurrentValue.Detection;
        var (appName, status) = SplitName(name, detection);
        var patterns = GetPatterns(detection.BadgePatterns);

        if (TryMatch(overlayDescription, patterns, out var badge) || TryMatch(status, patterns, out badge))
        {
            return new ButtonReading(appName, badge);
        }

        if (detection.TreatUnmatchedOverlayAsBadge && !string.IsNullOrWhiteSpace(overlayDescription))
        {
            return new ButtonReading(appName, new BadgeInfo(null, overlayDescription.Trim()));
        }

        return new ButtonReading(appName, null);
    }

    private static (string AppName, string Status) SplitName(string name, DetectionSettings detection)
    {
        var text = name.Trim();
        foreach (var suffix in detection.IgnoredNameSuffixes)
        {
            if (!string.IsNullOrEmpty(suffix) && text.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                text = text[..^suffix.Length].TrimEnd();
            }
        }

        var separator = detection.NameSeparator;
        var index = string.IsNullOrEmpty(separator) ? -1 : text.IndexOf(separator, StringComparison.Ordinal);
        return index < 0
            ? (text, string.Empty)
            : (text[..index].Trim(), text[(index + separator.Length)..].Trim());
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Ignoring invalid badge pattern {Pattern}")]
    private partial void LogInvalidPattern(string pattern, Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Badge pattern {Pattern} timed out")]
    private partial void LogPatternTimeout(string pattern, Exception exception);

    private bool TryMatch(string? text, IReadOnlyList<Regex> patterns, out BadgeInfo? badge)
    {
        badge = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var trimmed = text.Trim();
        foreach (var pattern in patterns)
        {
            var match = SafeMatch(pattern, trimmed);
            if (!match.Success)
            {
                continue;
            }

            var countGroup = match.Groups["count"];
            if (!countGroup.Success)
            {
                badge = new BadgeInfo(null, trimmed);
                return true;
            }

            var count = int.TryParse(countGroup.ValueSpan, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed)
                ? parsed
                : int.MaxValue;
            badge = count > 0 ? new BadgeInfo(count, trimmed) : null;
            return true;
        }

        return false;
    }

    private Match SafeMatch(Regex pattern, string text)
    {
        try
        {
            return pattern.Match(text);
        }
        catch (RegexMatchTimeoutException ex)
        {
            LogPatternTimeout(pattern.ToString(), ex);
            return Match.Empty;
        }
    }

    private IReadOnlyList<Regex> GetPatterns(string[] source)
    {
        var compiled = _compiled;
        if (compiled is not null && ReferenceEquals(compiled.Source, source))
        {
            return compiled.Patterns;
        }

        var patterns = new List<Regex>(source.Length);
        foreach (var pattern in source)
        {
            try
            {
                patterns.Add(new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, MatchTimeout));
            }
            catch (ArgumentException ex)
            {
                LogInvalidPattern(pattern, ex);
            }
        }

        _compiled = new CompiledPatterns(source, patterns);
        return patterns;
    }

    private sealed record CompiledPatterns(string[] Source, IReadOnlyList<Regex> Patterns);
}
