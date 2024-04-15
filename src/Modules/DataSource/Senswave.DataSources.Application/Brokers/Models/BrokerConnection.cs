using MediatR;
using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Formatter;
using MQTTnet.Server;
using Senswave.DataSources.Application.Brokers.Events;
using Senswave.DataSources.Domain.Brokers.Models;
using Senswave.DataSources.Domain.Brokers.ValueObjects;
using System.Text;

namespace Senswave.DataSources.Application.Brokers.Models;

public class BrokerConnection(Guid id, IMediator mediator, IManagedMqttClient mqttClient, ILogger<BrokerConnection> logger) : IBrokerConnection
{
    public IManagedMqttClient MqttClient => mqttClient;

    public bool IsWorking { get; private set; }

    private readonly Dictionary<Guid, string> _subscribtions = [];
    private readonly Guid _id = id;

    public async Task Start(BrokerInfo info, BrokerCredentials credentials)
    {
        var mqttOptionsBuilder = new MqttClientOptionsBuilder()
            .WithClientId(info.ClientName)
            .WithTcpServer(info.Url, info.Port)
            .WithCredentials(credentials.Username, credentials.Password)
            .WithProtocolVersion(MqttProtocolVersion.V500)
            .WithMaximumPacketSize(1 * 1024)
            .WithReceiveMaximum(1000)
            .WithKeepAlivePeriod(TimeSpan.FromSeconds(30))
            .WithCleanSession();

        //TODO: Add protocol version

        if (info.Protocol == "tls")
        {
            var tlsOptions = new MqttClientTlsOptions
            {
                UseTls = true
            };

            mqttOptionsBuilder.WithTlsOptions(tlsOptions);
        }

        var mqttOptions = mqttOptionsBuilder.Build();

        var options = new ManagedMqttClientOptionsBuilder()
            .WithAutoReconnectDelay(TimeSpan.FromSeconds(15))
            .WithClientOptions(mqttOptions)
            .Build();

        foreach (var subscribtion in _subscribtions)
        {
            //TODO: add qos, retain
            await mqttClient.SubscribeAsync(subscribtion.Value);
        }

        mqttClient.ApplicationMessageReceivedAsync += Received;
        mqttClient.DisconnectedAsync += Disconnected;
        mqttClient.ConnectedAsync += Connected;

        await mqttClient.StartAsync(options);
    }

    public async Task Stop()
    {
        await mqttClient.StopAsync(true);

        mqttClient.ApplicationMessageReceivedAsync -= Received;
        mqttClient.DisconnectedAsync -= Disconnected;
        mqttClient.ConnectedAsync -= Connected;
    }

    public async Task<bool> Publish(Guid control, string payload)
    {
        if (!_subscribtions.TryGetValue(control, out var topic))
        {
            logger.LogWarning("No subscribtion for control {control}", control);
            return false;
        }

        var message = new MqttApplicationMessage
        {
            Topic = topic,
            PayloadSegment = Encoding.UTF8.GetBytes(payload)
        };

        await mqttClient.EnqueueAsync(message);

        await mediator.Publish(message);

        return true;
    }

    public async Task Subscribe(Guid control, string topic)
    {
        if (_subscribtions.ContainsKey(control))
        {
            logger.LogWarning("Control {control} already subscribed", control);
            return;
        }

        _subscribtions.Add(control, topic);

        await mqttClient.SubscribeAsync(topic);
    }

    public async Task Unsubscribe(Guid control)
    {
        if (!_subscribtions.TryGetValue(control, out var topic))
        {
            logger.LogWarning("No subscribtion for control {control}", control);
            return;
        }

        await mqttClient.UnsubscribeAsync(topic);

        _subscribtions.Remove(control);
    }


    #region Events

    private async Task Received(MqttApplicationMessageReceivedEventArgs args)
    {
        //TODO: Edge case - when changing topic but received message on old topic;

        var control = _subscribtions
            .FirstOrDefault(x => x.Value == args.ApplicationMessage.Topic);

        if (control.Key != Guid.Empty)
        {
            logger.LogWarning("No control for topic {topic}", args.ApplicationMessage.Topic);
            return;
        }

        logger.LogInformation("Message received for control {control} on topic {topic}", control.Key, args.ApplicationMessage.Topic);

        var payload = Encoding.UTF8.GetString(args.ApplicationMessage.PayloadSegment);

        var message = new ProcessMessageNotification(_id, control.Key, payload);

        await mediator.Publish(message, default);
    }
    private Task Connected(MqttClientConnectedEventArgs args)
    {
        IsWorking = true;
        logger.LogWarning("Connection with id {brokerId} established", _id);
        return Task.CompletedTask;
    }

    private Task Disconnected(MqttClientDisconnectedEventArgs arg)
    {
        IsWorking = false;
        logger.LogWarning("Connection with id {brokerId} lost: {arg}", _id, arg);
        return Task.CompletedTask;
    }

    #endregion
}
