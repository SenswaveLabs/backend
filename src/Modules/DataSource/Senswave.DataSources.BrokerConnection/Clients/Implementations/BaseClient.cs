using MQTTnet;
using MQTTnet.Client;
using System.Text;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging;
using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;
using Senswave.Integration.DataSource.BrokerConnection.Logging;
using Senswave.Integration.DataSource.BrokerConnection.Events;

namespace Senswave.DataSources.BrokerConnection.Clients.Implementations;


// TODO: Add logging
// TODO: Concurrent Dictionary           
// TODO: Parametrize tls usage
// TODO: Test Reconnecting
public abstract class BaseClient : IClient
{
    #region Errors

    private static Error AlreadyConnected => Error.Failure("AlreadyConnected");
    private static Error AlreadyDisconnected => Error.Failure("AlreadyDisconnected");
    private static Error ClientNotConnected => Error.Failure("ClientNotConnected");

    #endregion

    private readonly Dictionary<string, DateTime> _subscribtions;
    private readonly MqttClientOptionsBuilder _optionsBuilder;

    private readonly ILogger<BaseClient> _logger;
    private readonly IDisposable _loggerScope;

    private readonly IMessageBus _bus;
    private readonly IMqttClient _client;

    public bool IsReconnecting { get; private set; } = false;
    public bool IsConnected => _client.IsConnected;
    public bool Remove { get; private set; } = false;
    public Guid BrokerId { get; private set; }
    public Guid SessionId { get; private set; }

    protected static CancellationToken DefaultCanncellation => new CancellationTokenSource(TimeSpan.FromSeconds(5)).Token;

    protected BaseClient(
        Guid brokerId,
        Guid sessionId,
        MqttFactory factory,
        MqttClientOptionsBuilder optionsBuilder,
        IMessageBus messageBus,
        ILogger<BaseClient> logger,
        IList<string> subscribtions)
    {

        BrokerId = brokerId;
        SessionId = sessionId;

        _optionsBuilder = optionsBuilder;
        _subscribtions = subscribtions.Select(x => (x, DateTime.UtcNow))
            .ToDictionary();

        _bus = messageBus;
        _logger = logger;
        _loggerScope = logger.BeginScope("[BrokerId: {brokerId}][SessionId: {sessionId}]", brokerId, sessionId)!;

        _client = factory.CreateMqttClient();
        _client.ConnectedAsync += OnConnected;
        _client.DisconnectedAsync += OnDisconnected;
        _client.ApplicationMessageReceivedAsync += OnReceived;
    }

    public async virtual Task<IResult> Restart(CancellationToken cancellationToken = default)
    {
        if (_client.IsConnected) 
            return Result.Failure([AlreadyConnected]);
        
        await _client.ReconnectAsync(cancellationToken);

        return Result.Success();
    }

    public async virtual Task<IResult> Start(string username, string password, CancellationToken cancellationToken = default)
    {
        try
        {
            if (_client.IsConnected)
                return Result.Failure([AlreadyConnected]);

            _optionsBuilder
                .WithCredentials(username, password);
                
            var options = _optionsBuilder.Build();

            var result = await _client.ConnectAsync(options, cancellationToken);

            return Result.Success();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Failed to start connection with broker");
            return Result.Failure([]);
        }
    }

    public async virtual Task<IResult> Stop(CancellationToken cancellationToken = default)
    {
        if (!_client.IsConnected)
            return Result.Failure([AlreadyDisconnected]);

        await _client.DisconnectAsync(cancellationToken: cancellationToken);
        return Result.Success();
    }

    public async virtual Task<IResult> Publish(string topic, string payload, CancellationToken cancellation = default)
    {
        if (!_client.IsConnected)
            return Result.Failure([ClientNotConnected]);

        await _client.PublishAsync(BuildMessage(topic, payload), cancellation);

        return Result.Success();
    }

    public async virtual Task<IResult> Subscribe(string topic, CancellationToken cancellationToken = default)
    {
        if (_subscribtions.ContainsKey(topic))
            return Result.Success();

        _subscribtions.Add(topic, DateTime.UtcNow);

        if (!_client.IsConnected)
            return Result.Success();

        await _client.SubscribeAsync(BuildSubscribtion(topic), cancellationToken);

        return Result.Success();
    }

    public async virtual Task<IResult> Unsubscribe(string topic, CancellationToken cancellationToken = default)
    {
        _subscribtions.Remove(topic);

        if (_client.IsConnected)
            await _client.UnsubscribeAsync(BuildUnsubscribtion(topic), cancellationToken);
        
        return Result.Success();
    }

    #region Callbacks

    protected virtual async Task OnReceived(MqttApplicationMessageReceivedEventArgs args)
    {
        if (!_subscribtions.TryGetValue(args.ApplicationMessage.Topic, out var result))
        {
            _logger.LogDebug("Unsubscribbing to topic that should not be subscribed");
            await _client.UnsubscribeAsync(args.ApplicationMessage.Topic);
            return;
        }

        if (DateTime.UtcNow - result < TimeSpan.FromSeconds(1))
        {
            _logger.LogWarning("Received message too fast.");
            return;
        }

        _subscribtions[args.ApplicationMessage.Topic] = DateTime.UtcNow;

        var message = new MessageReceivedEvent()
        {
            Payload = Encoding.UTF8.GetString(args.ApplicationMessage.PayloadSegment),
            Topic = args.ApplicationMessage.Topic,
            BrokerId = BrokerId
        };

        await _bus.Publish(message, DefaultCanncellation);
    }

    protected virtual async Task OnConnected(MqttClientConnectedEventArgs args)
    {
        _logger.LogInformation("Client connected");
        await _bus.Publish(Connected(), DefaultCanncellation);

        foreach (var (topic, _) in _subscribtions)
        {
            _logger.LogDebug("Subscribing to topic: {topic}", topic);
            await _client.SubscribeAsync(BuildSubscribtion(topic));
        }

        Remove = false;
    }

    protected virtual async Task OnDisconnected(MqttClientDisconnectedEventArgs arg)
    {
        //TODO: Rethink mechanism -> it causes a loop
        //if (arg.Reason == MqttClientDisconnectReason.SessionTakenOver)
        //{
        //    _logger.LogWarning("Session was taken over");
        //    await _bus.Publish(ConnectionBrokern(), DefaultCanncellation);
        //    Remove = true;
        //    return;
        //}

        if (arg.Reason == MqttClientDisconnectReason.NotAuthorized)
        {
            _logger.LogWarning("Invalid credentials");
            await _bus.Publish(ConnectionBrokern(), DefaultCanncellation);
            Remove = true;
            return;
        }

        if (IsReconnecting)
            return;

        IsReconnecting = true;

        await _bus.Publish(Disconnected(), DefaultCanncellation);

        for  (int tries = 0; tries < 5; tries++)
        {
            await Task.Delay(tries * 3 * 1000);
            await _client.ReconnectAsync();

            if (_client.IsConnected) 
            {
                _logger.LogInformation("Succeeded to reconnect with Client");
                return;
            }
        }

        if (_client.IsConnected)
        {
            _logger.LogInformation("Succeeded to reconnect with Client");
            return;
        }

        IsReconnecting = false;
        Remove = true;
    }

    #endregion

    #region Protected

    protected static MqttClientSubscribeOptions BuildSubscribtion(string topic)
    {
        var topicFilter = new MqttTopicFilterBuilder()
            .WithTopic(topic)
            .Build();

        return new MqttClientSubscribeOptionsBuilder()
            .WithTopicFilter(topicFilter)
            .Build();
    }

    protected static MqttClientUnsubscribeOptions BuildUnsubscribtion(string topic)
    {
        var topicFilter = new MqttTopicFilterBuilder()
            .WithTopic(topic)
            .Build();

        return new MqttClientUnsubscribeOptionsBuilder()
            .WithTopicFilter(topicFilter)
            .Build();
    }

    protected static MqttApplicationMessage BuildMessage(string topic, string payload) 
        => new MqttApplicationMessageBuilder()
           .WithTopic(topic)
           .WithPayload(payload).Build();

    #endregion

    #region Messages

    protected LogConnectionBroken ConnectionBrokern() => new()
    {
        BrokerId = BrokerId,
        SessionId = SessionId,
    };

    protected LogConnected Connected() => new()
    {
        BrokerId = BrokerId,
        SessionId = SessionId,
    };

    protected LogDisconnected Disconnected() => new()
    {
        BrokerId = BrokerId,
        SessionId = SessionId,
    };

    #endregion

    #region IDisposable

    public void Dispose()
    {
        _loggerScope.Dispose();
        _client.Dispose();
        _subscribtions.Clear();
    }

    #endregion
}
