using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.Devices.Application.Diagnostics;

public sealed class DevicesInventoryMetrics
{
    public const string DevicesName = "senswave.inventory.devices";

    private long _devices;

    public DevicesInventoryMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(SenswaveMeters.Devices);

        meter.CreateObservableGauge(
            DevicesName,
            () => Interlocked.Read(ref _devices),
            unit: "{device}",
            description: "Number of devices.");
    }

    public void SetDevices(long count) => Interlocked.Exchange(ref _devices, count);
}
