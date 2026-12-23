using Microsoft.Extensions.Hosting;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Diagnostics.Metrics;

namespace Senswave.DataSources.BrokerConnection.Diagnostics;

/// <summary>
/// Metrics of the MQTT connections held by this worker. Registered as a hosted service only so
/// that the gauge exists from the start, before the first client is created.
/// </summary>
public sealed class BrokerConnectionMetrics : IHostedService
{
    public const string ClientsName = "senswave.mqtt.clients";
    public const string MessagesPublishedName = "senswave.mqtt.messages.published";

    private readonly Counter<long> _messagesPublished;

    public BrokerConnectionMetrics(IMeterFactory meterFactory, IClientService clientService)
    {
        var meter = meterFactory.Create(SenswaveMeters.BrokerConnection);

        meter.CreateObservableGauge(
            ClientsName,
            () =>
            {
                var (connected, disconnected) = clientService.CountClients();

                return new Measurement<int>[]
                {
                    new(connected, new KeyValuePair<string, object?>("mqtt.client.connected", true)),
                    new(disconnected, new KeyValuePair<string, object?>("mqtt.client.connected", false))
                };
            },
            unit: "{client}",
            description: "MQTT clients of this worker, by whether they are connected.");

        _messagesPublished = meter.CreateCounter<long>(
            MessagesPublishedName,
            unit: "{message}",
            description: "Messages published to brokers.");
    }

    public void RecordMessagePublished(Result result)
    {
        if (result.IsSuccess)
        {
            _messagesPublished.Add(1, new KeyValuePair<string, object?>("mqtt.message.result", "success"));
            return;
        }

        _messagesPublished.Add(1,
            new KeyValuePair<string, object?>("mqtt.message.result", "failure"),
            new KeyValuePair<string, object?>("error.type", SenswaveMeters.ErrorType(result)));
    }

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
