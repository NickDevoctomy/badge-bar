using System.Diagnostics.CodeAnalysis;
using BadgeBar.Core.Native;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IUserNotificationState"/> over <c>SHQueryUserNotificationState</c>.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Thin shell adapter; behaviour is exercised by running the app.")]
public sealed class ShellUserNotificationState : IUserNotificationState
{
    /// <inheritdoc />
    public bool IsFullscreenOrBusy() =>
        NativeMethods.SHQueryUserNotificationState(out var state) >= 0
        && state is NativeMethods.QunsBusy or NativeMethods.QunsRunningD3DFullScreen or NativeMethods.QunsPresentationMode;
}
