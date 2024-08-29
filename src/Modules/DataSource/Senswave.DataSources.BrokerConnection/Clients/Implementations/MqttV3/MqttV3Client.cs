using MQTTnet.Client;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Clients.Options;
using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;
using System.Collections.Concurrent;
using System.Text;

namespace Senswave.DataSources.BrokerConnection.Clients.Implementations.MqttV3;

public class MqttV3Client(
        Guid brokerId,
        Guid sessionId,
        IList<string> subscribtions,
        IMqttClient client,
        MqttClientOptionsBuilder optionsBuilder,
        IMessageBus messageBus,
        ILogger<BaseClient> logger,
        ClientOptions options)
    : BaseClient(brokerId, sessionId, subscribtions, client, optionsBuilder, messageBus, logger, options)
{

    #region Errors
    protected static Error FailedToSendMessage => Error.Failure("FailedToSendMessage");

    #endregion

    #region Properties

    protected readonly ConcurrentDictionary<string, ConcurrentDictionary<DateTime, string>> _publishedMessages = new();

    protected readonly int PublishTimeout = options.MqttV3.PublishTimeoutMiliseconds;

    protected readonly TimeSpan MessageTimeout = TimeSpan.FromMilliseconds(options.MqttV3.MessageTimeoutMiliseconds);

    #endregion

    #region Semaphores

    protected readonly SemaphoreSlim _publishSemaphore = new(1, 1);

    #endregion

    public override async Task<IResult> Publish(string topic, string payload, CancellationToken cancellation = default)
    {
        var enteredSemaphore = false;

        try
        {
            if (!_client.IsConnected)
            {
                _logger.LogDebug("[BrokerId: {brokerId}] [SessionId: {sessionId}] Cannot publish message when client is disconnected.", BrokerId, SessionId);
                return Result.Failure([ClientNotConnected]);
            }

            var access = await _restartSemaphore.WaitAsync(PublishTimeout, cancellation);

            // If no access return
            if (!access)
                return Result.Failure([FailedToSendMessage]);

            enteredSemaphore = true;

            await _client.PublishAsync(BuildMessage(topic, payload), cancellation);

            _logger.LogInformation("[BrokerId: {brokerId}] [SessionId: {sessionId}] [Topic: {topic}] Message published.", BrokerId, SessionId, topic);

            if (!_publishedMessages.TryGetValue(topic, out var value))
            {
                var dict = new ConcurrentDictionary<DateTime, string>();
                dict[DateTime.UtcNow] = payload;
                _publishedMessages.TryAdd(topic, dict);
            }
            else
                value[DateTime.UtcNow] = payload;

            return Result.Success();
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("[BrokerId: {brokerId}] [SessionId: {sessionId}] Publish operation was cancelled.", BrokerId, SessionId);
            return Result.Failure([OperationCancelled]);
        }
        finally
        {
            if (enteredSemaphore)
                _restartSemaphore.Release();
        }
    }

    #region Callbacks

    protected override async Task OnReceived(MqttApplicationMessageReceivedEventArgs args)
    {
        var payloadLength = args.ApplicationMessage.PayloadSegment.Count;

        if (payloadLength > _options.MaximalSizeOfMessageInBytes)
        {
            _logger.LogWarning("[BrokerId: {brokerId}] [SessionId: {sessionId}] [Topic: {topic}] Message is too long ignoring message.");
            return;
        }

        var message = Encoding.UTF8.GetString(args.ApplicationMessage.PayloadSegment);

        if (_publishedMessages.TryGetValue(args.ApplicationMessage.Topic, out var dictionary))
        {
            //remove all items older than MessageTimeout
            dictionary!.Where(x => x.Key + MessageTimeout < DateTime.UtcNow)
                .Select(x => x.Key)
                .ToList()
                .ForEach(x => dictionary!.TryRemove(x, out _));

            if (dictionary!.Any(x => x.Value == message))
            {
                dictionary!.TryRemove(dictionary.First(x => x.Value == message).Key, out _);
                _logger.LogDebug("[BrokerId: {brokerId}] [SessionId: {sessionId}] [Topic: {topic}] Ignoring duplicate message.");
                return;
            }
        }

        await ProcessReceivedMessage(args.ApplicationMessage.Topic, message);
    }

    #endregion
}
