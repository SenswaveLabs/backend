using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;
using Senswave.Integration.DataSource.Events;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.CreateSubscribtionForUser;

internal sealed class CreateSubscribtionForUserHandler(
    TimeProvider timeProvider,
    IMessageBus messageBus,
    ISubscribtionCommandRepository commandRepository,
    ISubscribtionQueryRepository queryRepository,
    IOptionsSnapshot<BrokerOptions> options,
    ILogger<CreateSubscribtionForUserHandler> logger) : ICommandHandler<CreateSubscribtionForUserCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateSubscribtionForUserCommand request, CancellationToken cancellationToken)
    {
        var brokerExists = await queryRepository
            .BrokerExistsForOwner(request.BrokerId, request.UserId, cancellationToken);

        if (!brokerExists)
        {
            logger.LogWarning("[BrokerId: {BrokerId}] Failed to find broker for subscription creation.",
                request.BrokerId);

            return Result<Guid>.Failure(CreateSubscribtionForUserErrors.BrokerNotFound);
        }

        var existingSubscribtion = await queryRepository
            .GetSubscribtion(request.BrokerId, request.Topic, cancellationToken);

        if (existingSubscribtion is not null)
        {
            logger.LogWarning("[BrokerId: {BrokerId}] [Topic: {Topic}] Subscription already exists for topic.",
                request.BrokerId, request.Topic);

            return Result<Guid>.Failure(CreateSubscribtionForUserErrors.SubscribtionAlreadyExists);
        }

        var currentCount = await queryRepository.CountSubscribtions(request.BrokerId, cancellationToken);

        if (options.Value.Limits.BrokerSubscribtions <= currentCount)
        {
            logger.LogWarning("[BrokerId: {BrokerId}] [MaxSubscriptions: {MaxSubscriptions}] Maximum number of subscriptions reached.",
                request.BrokerId, options.Value.Limits.BrokerSubscribtions);

            return Result<Guid>.Failure(CreateSubscribtionForUserErrors.MaximalNumberOfSubscribtions);
        }

        await commandRepository.CreateSubscribtion(request.BrokerId, request.Topic, cancellationToken);

        var createdSubscribtion = await queryRepository
            .GetSubscribtion(request.BrokerId, request.Topic, cancellationToken);

        if (createdSubscribtion is null)
        {
            logger.LogError("[BrokerId: {BrokerId}] [Topic: {Topic}] Failed to create subscription for topic.",
                request.BrokerId, request.Topic);

            return Result<Guid>.Failure(CreateSubscribtionForUserErrors.FailedToCreateSubscribtion);
        }

        var message = new SubscribeNotification
        {
            BrokerId = request.BrokerId,
            Topic = request.Topic
        };

        await messageBus.Publish(message, cancellationToken);
        await messageBus.Publish(new DataSourceChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DataSourceId = request.BrokerId,
            OwnerId = request.UserId,
            Resource = DataSourceChangeResource.Subscriptions,
            Change = DataSourceChangeKind.Created,
            SubscriptionId = createdSubscribtion.Id,
        }, cancellationToken);

        logger.LogInformation("[BrokerId: {BrokerId}] [Topic: {Topic}] Subscription created for topic.",
            request.BrokerId, request.Topic);

        return Result<Guid>.Success(createdSubscribtion.Id);
    }
}
