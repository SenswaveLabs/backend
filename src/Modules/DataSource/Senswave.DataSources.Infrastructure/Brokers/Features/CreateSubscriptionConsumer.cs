using MediatR;
using Senswave.DataSources.Application.Brokers.Brokers.Features.CreateSubscribtion;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Features;

public class CreateSubscriptionConsumer(
    IMediator mediator,
    ISubscribtionQueryRepository queryRepository,
    ILogger<CreateSubscriptionConsumer> logger) : IConsumer<CreateSubscriptionRequest>
{
    private static CreateSubscriptionResponse Failure(Error error) => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = error
    };

    private static CreateSubscriptionResponse Success(Guid subscribtionId, bool created) => new()
    {
        StatusCode = InternalRequestStatus.Success,
        SubscriptionId = subscribtionId,
        Created = created
    };

    public async Task Consume(ConsumeContext<CreateSubscriptionRequest> context)
    {
        var existedBeforeRequest = await queryRepository.GetSubscribtion(
            context.Message.BrokerId,
            context.Message.Topic,
            context.CancellationToken) is not null;

        var command = new CreateSubscribtionCommand
        {
            BrokerId = context.Message.BrokerId,
            FailWhenTopicAlreadyExists = false,
            Topic = context.Message.Topic
        };

        var result = await mediator.Send(command);

        if (result.IsSuccess)
        {
            logger.LogInformation("[BrokerId: {BrokerId}] Consumer created subscription.",
                context.Message.BrokerId);

            await context.RespondAsync(Success(result.Data, !existedBeforeRequest));
            return;
        }

        logger.LogError("[BrokerId: {BrokerId}] Consumer failed to create subscription.",
            context.Message.BrokerId);

        await context.RespondAsync(Failure(result.Errors.First()));
    }
}
