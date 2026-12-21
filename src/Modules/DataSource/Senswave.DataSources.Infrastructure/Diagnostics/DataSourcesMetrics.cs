using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.DataSources.Infrastructure.Diagnostics;

/// <summary>
/// MQTT events that the worker reports to the API. The worker keeps its own meter for the state
/// of its connections.
/// </summary>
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

    public void RecordMessageReceived(MqttMessageResult result) =>
        _messagesReceived.Add(1, new KeyValuePair<string, object?>("mqtt.message.result", ResultName(result)));

    /// <param name="reason">A reason from the worker: a name of an MQTT disconnect reason or a fixed text.</param>
    public void RecordDisconnection(string reason) =>
        _disconnections.Add(1, new KeyValuePair<string, object?>("mqtt.disconnect.reason", reason));

    /// <param name="reason">A reason from the worker: a name of an MQTT disconnect reason or a fixed text.</param>
    public void RecordReconnect(string reason) =>
        _reconnects.Add(1, new KeyValuePair<string, object?>("mqtt.disconnect.reason", reason));

    private static string ResultName(MqttMessageResult result) => result switch
    {
        MqttMessageResult.Accepted => "accepted",
        MqttMessageResult.RateLimited => "rate_limited",
        MqttMessageResult.Unmatched => "unmatched",
        _ => "unknown"
    };
}
