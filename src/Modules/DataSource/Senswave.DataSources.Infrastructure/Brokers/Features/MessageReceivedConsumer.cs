using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Enums;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Events;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.DataSources.Infrastructure.Brokers.Features;

internal class MessageReceivedConsumer(IPublishMessageBus messageBus,
    ISubscribtionRepository repository,
    ISessionRepository sessionRepository,
    ILogger<MessageReceivedConsumer> logger)
    : IConsumer<MessageReceivedEvent>
{
    public async Task Consume(ConsumeContext<MessageReceivedEvent> context)
    {
        var subscribtion = await repository.GetSubscriptionByTopic(context.Message.BrokerId, context.Message.Topic, context.CancellationToken);

        if (subscribtion == null)
        {
            logger.LogError("[Broker: {brokerId}] [Topic: {topic}] Failed to match subscribtion for topic.",
                context.Message.BrokerId,
                context.Message.Topic);
            return;
        }

        logger.LogDebug("[Broker: {brokerId}] [Topic: {topic}] [Subscribtion: {subscribtionId}] Subscribtion found for topic.",
            context.Message.BrokerId,
            context.Message.Topic,
            subscribtion.Id);


        await sessionRepository.AddSessionLog(context.Message.SessionId, CreateLog(context.Message), context.CancellationToken);

        var message = new MessageReceivedFromDeviceEvent
        {
            BrokerId = context.Message.BrokerId,
            SubscribtionId = subscribtion.Id,
            Payload = context.Message.Payload
        };

        await messageBus.Publish(message, context.CancellationToken);
    }

    #region Privates

    private static Log CreateLog(MessageReceivedEvent message)
    {
        var jsonObject = new JsonObject()
        {
            ["Topic"] = message.Topic
        };

        return new()
        {
            Type = SessionEventType.MessageReceived,

            Data = jsonObject.ToJsonString(),

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };
    }

    #endregion
}
