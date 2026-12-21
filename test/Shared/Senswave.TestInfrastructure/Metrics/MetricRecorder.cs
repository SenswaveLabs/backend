using System.Diagnostics.Metrics;

namespace Senswave.TestInfrastructure.Metrics;

public sealed record RecordedMeasurement<T>(T Value, IReadOnlyDictionary<string, object?> Tags) where T : struct
{
    public object? Tag(string name) => Tags.TryGetValue(name, out var value) ? value : null;
}

/// <summary>
/// Records the measurements of one instrument created by one <see cref="TestMeterFactory"/>.
/// </summary>
public sealed class MetricRecorder<T> : IDisposable where T : struct
{
    private readonly MeterListener _listener = new();
    private readonly List<RecordedMeasurement<T>> _measurements = [];
    private readonly Lock _lock = new();

    public MetricRecorder(TestMeterFactory factory, string instrumentName)
    {
        _listener.InstrumentPublished = (instrument, listener) =>
        {
            if (instrument.Meter.Scope == factory && instrument.Name == instrumentName)
                listener.EnableMeasurementEvents(instrument);
        };

        _listener.SetMeasurementEventCallback<T>((_, value, tags, _) =>
        {
            var recorded = new RecordedMeasurement<T>(value, tags.ToArray().ToDictionary(x => x.Key, x => x.Value));

            lock (_lock)
                _measurements.Add(recorded);
        });

        _listener.Start();
    }

    public IReadOnlyList<RecordedMeasurement<T>> Measurements
    {
        get
        {
            lock (_lock)
                return [.. _measurements];
        }
    }

    /// <summary>Reads observable instruments, such as gauges, once.</summary>
    public IReadOnlyList<RecordedMeasurement<T>> Observe()
    {
        lock (_lock)
            _measurements.Clear();

        _listener.RecordObservableInstruments();
        return Measurements;
    }

    public void Dispose() => _listener.Dispose();
}
