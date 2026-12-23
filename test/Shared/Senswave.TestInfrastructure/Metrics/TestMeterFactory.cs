using System.Collections.Concurrent;
using System.Diagnostics.Metrics;

namespace Senswave.TestInfrastructure.Metrics;

/// <summary>
/// Creates meters that only this test sees. Tests in parallel create meters with the same name,
/// so a <see cref="MetricRecorder{T}"/> listens only to the meters of one factory.
/// </summary>
public sealed class TestMeterFactory : IMeterFactory
{
    private readonly ConcurrentBag<Meter> _meters = [];

    public IReadOnlyCollection<Meter> Meters => _meters;

    public Meter Create(MeterOptions options)
    {
        var meter = new Meter(options.Name, options.Version, options.Tags, scope: this);
        _meters.Add(meter);
        return meter;
    }

    public void Dispose()
    {
        foreach (var meter in _meters)
            meter.Dispose();
    }
}
