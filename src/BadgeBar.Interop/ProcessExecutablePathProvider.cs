using System.Diagnostics.CodeAnalysis;
using BadgeBar.Core.Native;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IExecutablePathProvider"/> over <see cref="Environment.ProcessPath"/>.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Thin runtime adapter.")]
public sealed class ProcessExecutablePathProvider : IExecutablePathProvider
{
    /// <inheritdoc />
    public string ExecutablePath =>
        Environment.ProcessPath ?? throw new InvalidOperationException("The process path is not available.");
}
