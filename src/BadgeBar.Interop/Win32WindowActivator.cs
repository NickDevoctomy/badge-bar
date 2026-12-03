using System.Diagnostics.CodeAnalysis;
using BadgeBar.Core.Native;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IWindowActivator"/> over <c>ShowWindow</c> and <c>SetForegroundWindow</c>.
/// </summary>
/// <remarks>
/// Windows lets a process take the foreground when it received the last input event, which Badge Bar has
/// just done because the user clicked it.
/// </remarks>
[ExcludeFromCodeCoverage(Justification = "Thin Win32 adapter; behaviour is exercised by running the app.")]
public sealed class Win32WindowActivator : IWindowActivator
{
    /// <inheritdoc />
    public bool Activate(nint window)
    {
        if (NativeMethods.IsIconic(window))
        {
            NativeMethods.ShowWindow(window, NativeMethods.SwRestore);
        }

        return NativeMethods.SetForegroundWindow(window);
    }
}
