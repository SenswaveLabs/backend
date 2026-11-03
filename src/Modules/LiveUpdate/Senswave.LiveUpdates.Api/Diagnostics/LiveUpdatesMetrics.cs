using System.Diagnostics.Metrics;

namespace Senswave.LiveUpdates.Api.Diagnostics;

public sealed class LiveUpdatesMetrics
{
    private readonly Counter<long> dataSourceUpdatesSent;
    private readonly Counter<long> dataSourceUpdateFailures;
    private readonly Counter<long> homeUpdatesSent;
    private readonly Counter<long> homeUpdateFailures;
    private readonly Counter<long> deviceUpdatesSent;
    private readonly Counter<long> deviceUpdateFailures;

    public LiveUpdatesMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(LiveUpdatesModule.DefaultMeterName);
        dataSourceUpdatesSent = meter.CreateCounter<long>("senswave.live_updates.datasource.sent");
        dataSourceUpdateFailures = meter.CreateCounter<long>("senswave.live_updates.datasource.failures");
        homeUpdatesSent = meter.CreateCounter<long>("senswave.live_updates.home.sent");
        homeUpdateFailures = meter.CreateCounter<long>("senswave.live_updates.home.failures");
        deviceUpdatesSent = meter.CreateCounter<long>("senswave.live_updates.device.sent");
        deviceUpdateFailures = meter.CreateCounter<long>("senswave.live_updates.device.failures");
    }

    public void RecordDataSourceUpdateSent(string updateType, int groupCount) =>
        dataSourceUpdatesSent.Add(1,
            new KeyValuePair<string, object?>("signalr.update.type", updateType),
            new KeyValuePair<string, object?>("signalr.group.count", groupCount));

    public void RecordDataSourceUpdateFailure(string updateType) =>
        dataSourceUpdateFailures.Add(1,
            new KeyValuePair<string, object?>("signalr.update.type", updateType));

    public void RecordHomeUpdateSent(string updateType, int groupCount) =>
        homeUpdatesSent.Add(1,
            new KeyValuePair<string, object?>("signalr.update.type", updateType),
            new KeyValuePair<string, object?>("signalr.group.count", groupCount));

    public void RecordHomeUpdateFailure(string updateType) =>
        homeUpdateFailures.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));

    public void RecordDeviceUpdateSent(string updateType, int recipientCount) =>
        deviceUpdatesSent.Add(1,
            new KeyValuePair<string, object?>("signalr.update.type", updateType),
            new KeyValuePair<string, object?>("signalr.recipient.count", recipientCount));

    public void RecordDeviceUpdateFailure(string updateType) =>
        deviceUpdateFailures.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));
}
