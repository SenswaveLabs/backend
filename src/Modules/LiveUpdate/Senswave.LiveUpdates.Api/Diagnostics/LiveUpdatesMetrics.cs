using System.Diagnostics.Metrics;

namespace Senswave.LiveUpdates.Api.Diagnostics;

public sealed class LiveUpdatesMetrics
{
    private readonly Counter<long> _dataSourceUpdatesSent;
    private readonly Counter<long> _dataSourceUpdateFailures;
    private readonly Counter<long> _homeUpdatesSent;
    private readonly Counter<long> _homeUpdateFailures;
    private readonly Counter<long> _deviceUpdatesSent;
    private readonly Counter<long> _deviceUpdateFailures;
    private readonly Counter<long> _automationUpdatesSent;
    private readonly Counter<long> _automationUpdateFailures;

    public LiveUpdatesMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(LiveUpdatesModule.DefaultMeterName);
        _dataSourceUpdatesSent = meter.CreateCounter<long>("senswave.live_updates.datasource.sent");
        _dataSourceUpdateFailures = meter.CreateCounter<long>("senswave.live_updates.datasource.failures");
        _homeUpdatesSent = meter.CreateCounter<long>("senswave.live_updates.home.sent");
        _homeUpdateFailures = meter.CreateCounter<long>("senswave.live_updates.home.failures");
        _deviceUpdatesSent = meter.CreateCounter<long>("senswave.live_updates.device.sent");
        _deviceUpdateFailures = meter.CreateCounter<long>("senswave.live_updates.device.failures");
        _automationUpdatesSent = meter.CreateCounter<long>("senswave.live_updates.automation.sent");
        _automationUpdateFailures = meter.CreateCounter<long>("senswave.live_updates.automation.failures");
    }

    public void RecordDataSourceUpdateSent(string updateType, int groupCount) =>
        _dataSourceUpdatesSent.Add(1,
            new KeyValuePair<string, object?>("signalr.update.type", updateType),
            new KeyValuePair<string, object?>("signalr.group.count", groupCount));

    public void RecordDataSourceUpdateFailure(string updateType) =>
        _dataSourceUpdateFailures.Add(1,
            new KeyValuePair<string, object?>("signalr.update.type", updateType));

    public void RecordHomeUpdateSent(string updateType, int groupCount) =>
        _homeUpdatesSent.Add(1,
            new KeyValuePair<string, object?>("signalr.update.type", updateType),
            new KeyValuePair<string, object?>("signalr.group.count", groupCount));

    public void RecordHomeUpdateFailure(string updateType) =>
        _homeUpdateFailures.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));

    public void RecordDeviceUpdateSent(string updateType, int recipientCount) =>
        _deviceUpdatesSent.Add(1,
            new KeyValuePair<string, object?>("signalr.update.type", updateType),
            new KeyValuePair<string, object?>("signalr.recipient.count", recipientCount));

    public void RecordDeviceUpdateFailure(string updateType) =>
        _deviceUpdateFailures.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));

    public void RecordAutomationUpdateSent(string updateType) =>
        _automationUpdatesSent.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));

    public void RecordAutomationUpdateFailure(string updateType) =>
        _automationUpdateFailures.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));
}
