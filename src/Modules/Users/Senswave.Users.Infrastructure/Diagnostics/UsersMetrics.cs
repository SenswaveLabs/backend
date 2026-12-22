using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.Users.Infrastructure.Diagnostics;

public sealed class UsersMetrics
{
    public const string ActiveName = "senswave.users.active";
    public const string RegisteredName = "senswave.users.registered";

    public static readonly IReadOnlyList<(string Name, TimeSpan Length)> Windows =
    [
        ("1d", TimeSpan.FromDays(1)),
        ("7d", TimeSpan.FromDays(7)),
        ("30d", TimeSpan.FromDays(30))
    ];

    private readonly long[] _active = new long[Windows.Count];
    private long _registered;

    public UsersMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(SenswaveMeters.Users);

        meter.CreateObservableGauge(
            ActiveName,
            ObserveActive,
            unit: "{user}",
            description: "Unique users with an authenticated request in the window.");

        meter.CreateObservableGauge(
            RegisteredName,
            () => Interlocked.Read(ref _registered),
            unit: "{user}",
            description: "Number of user accounts.");
    }

    public void SetUsers(long registered, IReadOnlyList<long> active)
    {
        Interlocked.Exchange(ref _registered, registered);

        for (var i = 0; i < _active.Length && i < active.Count; i++)
            Interlocked.Exchange(ref _active[i], active[i]);
    }

    private IEnumerable<Measurement<long>> ObserveActive()
    {
        for (var i = 0; i < Windows.Count; i++)
        {
            yield return new Measurement<long>(
                Interlocked.Read(ref _active[i]),
                new KeyValuePair<string, object?>("activity.window", Windows[i].Name));
        }
    }
}
