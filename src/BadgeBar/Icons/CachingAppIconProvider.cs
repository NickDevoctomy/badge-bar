using System.Windows.Media;
using BadgeBar.Core.Icons;
using Microsoft.Extensions.Logging;

namespace BadgeBar.Icons;

/// <summary>
/// Loads icons from the shell once per app and size, including remembering apps that have no icon.
/// </summary>
public sealed partial class CachingAppIconProvider : IAppIconProvider
{
    private readonly IAppIconLoader _loader;
    private readonly IIconImageFactory _images;
    private readonly ILogger<CachingAppIconProvider> _logger;
    private readonly Dictionary<(string AppId, int Size), ImageSource?> _cache = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="CachingAppIconProvider"/> class.
    /// </summary>
    /// <param name="loader">The shell icon loader.</param>
    /// <param name="images">The image factory.</param>
    /// <param name="logger">The logger.</param>
    public CachingAppIconProvider(IAppIconLoader loader, IIconImageFactory images, ILogger<CachingAppIconProvider> logger)
    {
        _loader = loader;
        _images = images;
        _logger = logger;
    }

    /// <inheritdoc />
    public ImageSource? GetIcon(string appId, int sizePixels)
    {
        var key = (appId.ToUpperInvariant(), sizePixels);
        if (_cache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var icon = Load(appId, sizePixels);
        _cache[key] = icon;
        return icon;
    }

    private ImageSource? Load(string appId, int sizePixels)
    {
        try
        {
            var bitmap = _loader.Load(appId, sizePixels);
            if (bitmap is null)
            {
                LogNoIcon(appId);
                return null;
            }

            return _images.Create(bitmap);
        }
#pragma warning disable CA1031 // A broken shell icon must fall back to the monogram, not crash the bar.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            LogLoadFailed(appId, ex);
            return null;
        }
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "No shell icon for {AppId}; using a monogram")]
    private partial void LogNoIcon(string appId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Loading the icon for {AppId} failed")]
    private partial void LogLoadFailed(string appId, Exception exception);
}
