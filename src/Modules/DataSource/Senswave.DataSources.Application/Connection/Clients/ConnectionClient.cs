using MediatR;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Server;
using Senswave.DataSources.Application.Brokers.Extensions;
using Senswave.DataSources.Application.Connection.Extensions;
using Senswave.DataSources.Application.Connection.ModuleEvents;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.ValueObjects;
using Senswave.DataSources.Domain.Connection.Clients;
using System.Text;

namespace Senswave.DataSources.Application.Connection.Clients;

public class ConnectionClient(Guid id, 
    IMediator mediator, 
    IManagedMqttClient mqttClient, 
    ILogger<ConnectionClient> logger) : IConnectionClient
{
    public IManagedMqttClient MqttClient => mqttClient;

    public bool IsWorking { get; private set; }

    public DateTime StoppedWorkingUtc { get; private set; }

    public Guid Id => _id;
    private readonly Guid _id = id;

    private readonly Dictionary<Guid, string> _subscribtions = [];
    private readonly Dictionary<string, DateTime> _lastReceived = [];

    public async Task Start(BrokerInfo info, string username, string password, IList<Subscribtion> subscribtions)
    {
        if (info.ProtocolVersion.IsSupportedByManagedClient())
        {
            logger.LogInformation("[CC][{id}] Protocol not supported by managed client: {protocol}", Id, info.ProtocolVersion);
            return;
        }

        foreach (var subscribtion in subscribtions)
        {
            _subscribtions.Add(subscribtion.Id, subscribtion.Topic);
        }

        var mqttOptionsBuilder = new MqttClientOptionsBuilder()
            .WithClientId(info.ClientName)
            .WithTcpServer(info.Url, info.Port)
            .WithProtocolVersion(info.ProtocolVersion.ToMqttProtocolVersion())
            .WithKeepAlivePeriod(TimeSpan.FromSeconds(60));

        if (info.ProtocolVersion == BrokerProtocolVersion.MqttV5)
        {
            mqttOptionsBuilder
                .WithCleanStart()
                .WithMaximumPacketSize(2 * 1024);
        }
        else
        {
            mqttOptionsBuilder
                .WithCleanSession();
        }

        mqttOptionsBuilder.WithTlsOptions(new MqttClientTlsOptions { UseTls = true });
        mqttOptionsBuilder.WithCredentials(username, password);

        var mqttOptions = mqttOptionsBuilder.Build();

        var options = new ManagedMqttClientOptionsBuilder()
            .WithAutoReconnectDelay(TimeSpan.FromSeconds(15))
            .WithClientOptions(mqttOptions)
            .Build();

        foreach (var subscribtion in _subscribtions)
        {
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

    public async Task<bool> Publish(Guid subscribtion, string payload)
    {
        if (!_subscribtions.TryGetValue(subscribtion, out var topic))
        {
            logger.LogError("Subscribtion does not exist.");
            return false;
        }

        var message = new MqttApplicationMessage
        {
            Topic = topic,
            PayloadSegment = Encoding.UTF8.GetBytes(payload)
        };

        await mqttClient.EnqueueAsync(message);

        var processMessage = new MessageNotification(Id, subscribtion, payload);

        await mediator.Publish(processMessage);

        return true;
    }

    public async Task Subscribe(Guid subscribtion, string topic)
    {
        if (_subscribtions.ContainsKey(subscribtion))
        {
            logger.LogWarning("Subscribtion {control} already subscribed", subscribtion);
            return;
        }

        await mqttClient.SubscribeAsync(topic);

        _subscribtions.Add(subscribtion, topic);
    }

    public async Task Unsubscribe(Guid subscribtion)
    {
        if (!_subscribtions.TryGetValue(subscribtion, out var topic))
        {
            logger.LogWarning("Subscribtion: {sub} not found", subscribtion);
            return;
        }

        await mqttClient.UnsubscribeAsync(topic);

        _subscribtions.Remove(subscribtion);
    }


    #region Events

    private async Task Received(MqttApplicationMessageReceivedEventArgs args)
    {
        var subscribtion = _subscribtions
            .FirstOrDefault(x => x.Value == args.ApplicationMessage.Topic);

        if (subscribtion.Key == Guid.Empty)
        {
            logger.LogWarning("No subscribtion for topic {topic}", args.ApplicationMessage.Topic);
            return;
        }

        if (args.ApplicationMessage.PayloadSegment.Count > 2 * 1024)
        {
            logger.LogWarning("Message on topic {topic} ignored due to payload size.", args.ApplicationMessage.Topic);
            return;
        }

        if (_lastReceived.TryGetValue(args.ApplicationMessage.Topic, out var lastReceived))
        {

            if (DateTime.UtcNow - lastReceived < TimeSpan.FromSeconds(1))
            {
                logger.LogWarning("Message on topic {topic} ignored due to timespan.", args.ApplicationMessage.Topic);
                return;
            }
        }

        logger.LogInformation("Message received for subscribtion {control} on topic {topic}", subscribtion.Key, args.ApplicationMessage.Topic);

        var payload = Encoding.UTF8.GetString(args.ApplicationMessage.PayloadSegment);

        var message = new MessageNotification(Id, subscribtion.Key, payload);

        await mediator.Publish(message, default);
    }

    private Task Connected(MqttClientConnectedEventArgs args)
    {
        IsWorking = true;
        logger.LogWarning("Connection with id {brokerId} established", Id);
        return Task.CompletedTask;
    }

    private async Task Disconnected(MqttClientDisconnectedEventArgs arg)
    {
        IsWorking = false;

        logger.LogWarning("Connection with id {brokerId} lost: {arg}", Id, arg.Reason);

        if (arg.Reason == MqttClientDisconnectReason.SessionTakenOver)
        {
            logger.LogError("Connection {id} was taken over by another client.", Id);
        }

        StoppedWorkingUtc = DateTime.UtcNow;
        await mqttClient.StopAsync();
    }

    #endregion
}
