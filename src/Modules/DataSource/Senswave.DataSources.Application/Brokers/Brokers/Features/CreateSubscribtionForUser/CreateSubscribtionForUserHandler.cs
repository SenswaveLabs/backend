using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.CreateSubscribtionForUser;

internal sealed class CreateSubscribtionForUserHandler(
    IMessageBus messageBus,
    ISubscribtionCommandRepository commandRepository,
    ISubscribtionQueryRepository queryRepository,
    ILogger<CreateSubscribtionForUserHandler> logger) : ICommandHandler<CreateSubscribtionForUserCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateSubscribtionForUserCommand request, CancellationToken cancellationToken)
    {
        var brokerExists = await queryRepository
            .BrokerExistsForOwner(request.BrokerId, request.UserId, cancellationToken);

        if (!brokerExists)
        {
            logger.LogError("[Broker: {brokerId}] Failed to find broker for subscription creation.",
                request.BrokerId);

            return Result<Guid>.Failure(CreateSubscribtionForUserErrors.BrokerNotFound);
        }

        var existingSubscribtion = await queryRepository
            .GetSubscribtion(request.BrokerId, request.Topic, cancellationToken);

        if (existingSubscribtion is not null)
        {
            logger.LogError("[Broker: {brokerId}] Subscription already exists for topic: {topic}.",
                request.BrokerId, request.Topic);

            return Result<Guid>.Failure(CreateSubscribtionForUserErrors.SubscribtionAlreadyExists);
        }

        await commandRepository.CreateSubscribtion(request.BrokerId, request.Topic, cancellationToken);

        var createdSubscribtion = await queryRepository
            .GetSubscribtion(request.BrokerId, request.Topic, cancellationToken);

        if (createdSubscribtion is null)
        {
            logger.LogError("[Broker: {brokerId}] Failed to create subscription for topic: {topic}.",
                request.BrokerId, request.Topic);

            return Result<Guid>.Failure(CreateSubscribtionForUserErrors.FailedToCreateSubscribtion);
        }

        var message = new SubscribeNotification
        {
            BrokerId = request.BrokerId,
            Topic = request.Topic
        };

        await messageBus.Publish(message, cancellationToken);

        logger.LogInformation("[Broker: {brokerId}] Created subscription for topic: {topic}.",
            request.BrokerId, request.Topic);

        return Result<Guid>.Success(createdSubscribtion.Id);
    }
}
