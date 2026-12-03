using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using BadgeBar.Core.Native;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IWinEventHookFactory"/> over <c>SetWinEventHook</c>.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Thin Win32 adapter; behaviour is exercised by running the app.")]
public sealed class WinEventHookFactory : IWinEventHookFactory
{
    /// <inheritdoc />
    public IDisposable HookLocationChanges(int processId, Action<nint> onLocationChanged) =>
        new LocationChangeHook(processId, onLocationChanged);

    private sealed class LocationChangeHook : IDisposable
    {
        // Held in a field so the delegate outlives the native hook that calls it.
        private readonly NativeMethods.WinEventProc _callback;
        private nint _handle;

        public LocationChangeHook(int processId, Action<nint> onLocationChanged)
        {
            _callback = (_, _, window, objectId, childId, _, _) =>
            {
                if (objectId == NativeMethods.ObjIdWindow && childId == NativeMethods.ChildIdSelf)
                {
                    onLocationChanged(window);
                }
            };

            _handle = NativeMethods.SetWinEventHook(
                NativeMethods.EventObjectLocationChange,
                NativeMethods.EventObjectLocationChange,
                0,
                _callback,
                (uint)processId,
                0,
                NativeMethods.WinEventOutOfContext | NativeMethods.WinEventSkipOwnProcess);

            if (_handle == 0)
            {
                throw new Win32Exception("SetWinEventHook failed.");
            }
        }

        public void Dispose()
        {
            if (_handle == 0)
            {
                return;
            }

            NativeMethods.UnhookWinEvent(_handle);
            _handle = 0;
            GC.KeepAlive(_callback);
        }
    }
}
