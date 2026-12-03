namespace BadgeBar.Hosting;

/// <summary>
/// Controls the application's lifetime.
/// </summary>
public interface IAppLifetime
{
    /// <summary>Exits the application.</summary>
    void Shutdown();
}
