using System.Diagnostics.CodeAnalysis;
using BadgeBar.Core.Badges;
using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using FlaUI.Core;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;
using Microsoft.Extensions.Options;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="ITaskbarAutomation"/> over FlaUI's UIA3 client.
/// </summary>
/// <remarks>
/// The UIA client is created lazily on first use, which happens on a thread-pool (MTA) thread,
/// and the name, automation ID and help text are fetched in one cached round trip per scan.
/// </remarks>
[ExcludeFromCodeCoverage(Justification = "Thin UI Automation adapter; behaviour is exercised by running the app.")]
public sealed class FlaUiTaskbarAutomation : ITaskbarAutomation, IDisposable
{
    private readonly Lazy<UIA3Automation> _automation;

    /// <summary>
    /// Initializes a new instance of the <see cref="FlaUiTaskbarAutomation"/> class.
    /// </summary>
    /// <param name="settings">The current settings, used for UI Automation timeouts.</param>
    public FlaUiTaskbarAutomation(IOptionsMonitor<BadgeBarSettings> settings)
    {
        _automation = new Lazy<UIA3Automation>(
            () =>
            {
                var timeout = TimeSpan.FromMilliseconds(Math.Max(250, settings.CurrentValue.Detection.AutomationTimeoutMilliseconds));
                return new UIA3Automation { ConnectionTimeout = timeout, TransactionTimeout = timeout };
            },
            LazyThreadSafetyMode.ExecutionAndPublication);
    }

    /// <inheritdoc />
    public IReadOnlyList<TaskbarButton> FindButtons(nint hostWindow, string? buttonClassName)
    {
        var automation = _automation.Value;
        var root = automation.FromHandle(hostWindow);
        var conditions = automation.ConditionFactory;
        var condition = buttonClassName is null
            ? conditions.ByControlType(ControlType.Button)
            : conditions.ByClassName(buttonClassName);

        var cache = new CacheRequest { TreeScope = TreeScope.Element, AutomationElementMode = AutomationElementMode.Full };
        cache.Add(automation.PropertyLibrary.Element.Name);
        cache.Add(automation.PropertyLibrary.Element.AutomationId);
        cache.Add(automation.PropertyLibrary.Element.HelpText);

        using (cache.Activate())
        {
            return root.FindAllDescendants(condition)
                .Select(element => new TaskbarButton(
                    element.Properties.Name.ValueOrDefault ?? string.Empty,
                    element.Properties.AutomationId.ValueOrDefault ?? string.Empty,
                    element.Properties.HelpText.ValueOrDefault))
                .ToList();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_automation.IsValueCreated)
        {
            _automation.Value.Dispose();
        }
    }
}
