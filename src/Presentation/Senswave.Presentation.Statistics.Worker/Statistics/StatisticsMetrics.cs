using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.Presentation.Statistics.Worker.Statistics;

/// <summary>
/// Gauges with counts from the database. Each one is on the meter of its module, so the switch of
/// the module turns it off.
/// </summary>
public sealed class StatisticsMetrics(IMeterFactory meterFactory)
{
    private readonly Gauge<long> _registeredUsers = meterFactory.Create(SenswaveMeters.Users)
        .CreateGauge<long>("senswave.users.registered", "{user}", "Number of user accounts.");

    private readonly Gauge<long> _activeUsers = meterFactory.Create(SenswaveMeters.Users)
        .CreateGauge<long>("senswave.users.active", "{user}", "Unique users with an authenticated request in the window.");

    private readonly Gauge<long> _devices = meterFactory.Create(SenswaveMeters.Devices)
        .CreateGauge<long>("senswave.inventory.devices", "{device}", "Number of devices.");

    private readonly Gauge<long> _homes = meterFactory.Create(SenswaveMeters.Homes)
        .CreateGauge<long>("senswave.inventory.homes", "{home}", "Number of homes.");

    private readonly Gauge<long> _automations = meterFactory.Create(SenswaveMeters.Automations)
        .CreateGauge<long>("senswave.inventory.automations", "{automation}", "Number of automations.");

    private readonly Gauge<long> _brokers = meterFactory.Create(SenswaveMeters.DataSources)
        .CreateGauge<long>("senswave.inventory.brokers", "{broker}", "Number of brokers.");

    public void RecordRegisteredUsers(long count) => _registeredUsers.Record(count);

    public void RecordActiveUsers(int windowDays, long count) =>
        _activeUsers.Record(count, new KeyValuePair<string, object?>("activity.window", $"{windowDays}d"));

    public void RecordDevices(long count) => _devices.Record(count);

    public void RecordHomes(long count) => _homes.Record(count);

    public void RecordAutomations(bool enabled, long count) =>
        _automations.Record(count, new KeyValuePair<string, object?>("automation.enabled", enabled));

    public void RecordBrokers(long count) => _brokers.Record(count);
}
