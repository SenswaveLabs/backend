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
    private readonly Histogram<int> _recipients;

    public LiveUpdatesMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(LiveUpdatesModule.DefaultMeterName);
        _dataSourceUpdatesSent = meter.CreateCounter<long>("senswave.live_updates.datasource.sent");
        _dataSourceUpdateFailures = meter.CreateCounter<long>("senswave.live_updates.datasource.failures");
        _homeUpdatesSent = meter.CreateCounter<long>("senswave.live_updates.home.sent");
        _homeUpdateFailures = meter.CreateCounter<long>("senswave.live_updates.home.failures");
        _deviceUpdatesSent = meter.CreateCounter<long>("senswave.live_updates.device.sent");
        _deviceUpdateFailures = meter.CreateCounter<long>("senswave.live_updates.device.failures");

        // Counts of groups and recipients go to a histogram. As attributes of the counters, every
        // distinct count made a new time series.
        _recipients = meter.CreateHistogram(
            "senswave.live_updates.recipients",
            unit: "{recipient}",
            description: "SignalR groups or connections that one update is sent to.",
            advice: new InstrumentAdvice<int> { HistogramBucketBoundaries = [0, 1, 2, 5, 10, 25, 50, 100] });
    }

    public void RecordDataSourceUpdateSent(string updateType, int groupCount)
    {
        _dataSourceUpdatesSent.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));
        RecordRecipients("datasource", groupCount);
    }

    public void RecordDataSourceUpdateFailure(string updateType) =>
        _dataSourceUpdateFailures.Add(1,
            new KeyValuePair<string, object?>("signalr.update.type", updateType));

    public void RecordHomeUpdateSent(string updateType, int groupCount)
    {
        _homeUpdatesSent.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));
        RecordRecipients("home", groupCount);
    }

    public void RecordHomeUpdateFailure(string updateType) =>
        _homeUpdateFailures.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));

    public void RecordDeviceUpdateSent(string updateType, int recipientCount)
    {
        _deviceUpdatesSent.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));
        RecordRecipients("device", recipientCount);
    }

    public void RecordDeviceUpdateFailure(string updateType) =>
        _deviceUpdateFailures.Add(1, new KeyValuePair<string, object?>("signalr.update.type", updateType));

    private void RecordRecipients(string channel, int count) =>
        _recipients.Record(count, new KeyValuePair<string, object?>("signalr.channel", channel));
}
