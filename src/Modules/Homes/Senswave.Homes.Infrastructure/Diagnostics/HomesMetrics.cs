using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.Homes.Infrastructure.Diagnostics;

public sealed class HomesMetrics
{
    public const string HomesName = "senswave.inventory.homes";

    private long _homes;

    public HomesMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(SenswaveMeters.Homes);

        meter.CreateObservableGauge(
            HomesName,
            () => Interlocked.Read(ref _homes),
            unit: "{home}",
            description: "Number of homes.");
    }

    public void SetHomes(long count) => Interlocked.Exchange(ref _homes, count);
}
