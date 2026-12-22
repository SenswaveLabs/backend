using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.Automations.Application.Diagnostics;

public sealed class AutomationsInventoryMetrics
{
    public const string AutomationsName = "senswave.inventory.automations";

    private long _enabledAutomations;
    private long _disabledAutomations;

    public AutomationsInventoryMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(SenswaveMeters.Automations);

        meter.CreateObservableGauge(
            AutomationsName,
            () => new Measurement<long>[]
            {
                new(Interlocked.Read(ref _enabledAutomations), new KeyValuePair<string, object?>("automation.enabled", true)),
                new(Interlocked.Read(ref _disabledAutomations), new KeyValuePair<string, object?>("automation.enabled", false))
            },
            unit: "{automation}",
            description: "Number of automations.");
    }

    public void SetAutomations(long enabled, long disabled)
    {
        Interlocked.Exchange(ref _enabledAutomations, enabled);
        Interlocked.Exchange(ref _disabledAutomations, disabled);
    }
}
