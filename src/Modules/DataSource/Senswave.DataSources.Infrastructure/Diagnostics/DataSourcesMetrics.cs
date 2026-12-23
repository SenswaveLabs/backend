using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.DataSources.Infrastructure.Diagnostics;

public sealed class DataSourcesMetrics
{
    public const string MessagesReceivedName = "senswave.mqtt.messages.received";
    public const string DisconnectionsName = "senswave.mqtt.disconnections";
    public const string ReconnectsName = "senswave.mqtt.reconnects";

    private readonly Counter<long> _messagesReceived;
    private readonly Counter<long> _disconnections;
    private readonly Counter<long> _reconnects;

    public DataSourcesMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(SenswaveMeters.DataSources);

        _messagesReceived = meter.CreateCounter<long>(
            MessagesReceivedName,
            unit: "{message}",
            description: "Messages received from brokers, by what happened to them.");

        _disconnections = meter.CreateCounter<long>(
            DisconnectionsName,
            unit: "{disconnection}",
            description: "Broker clients that stopped, by reason.");

        _reconnects = meter.CreateCounter<long>(
            ReconnectsName,
            unit: "{reconnect}",
            description: "Broker clients that started to reconnect, by reason.");
    }

    public void RecordMessageAccepted() => RecordMessageReceived("accepted");

    public void RecordMessageRateLimited() => RecordMessageReceived("rate_limited");

    public void RecordMessageUnmatched() => RecordMessageReceived("unmatched");

    public void RecordDisconnection(string reason) =>
        _disconnections.Add(1, new KeyValuePair<string, object?>("mqtt.disconnect.reason", reason));

    public void RecordReconnect(string reason) =>
        _reconnects.Add(1, new KeyValuePair<string, object?>("mqtt.disconnect.reason", reason));

    private void RecordMessageReceived(string result) =>
        _messagesReceived.Add(1, new KeyValuePair<string, object?>("mqtt.message.result", result));
}
