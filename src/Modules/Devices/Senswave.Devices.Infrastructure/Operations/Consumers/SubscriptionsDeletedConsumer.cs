using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.DataSource.Events;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

/// <summary>
/// Unlinks the operations that used deleted subscriptions. They keep their name, values and widgets.
/// </summary>
public class SubscriptionsDeletedConsumer(
    IOperationCommandRepository commandRepository,
    IPublishMessageBus messageBus,
    ILogger<SubscriptionsDeletedConsumer> logger) : IConsumer<SubscriptionsDeletedEvent>
{
    public async Task Consume(ConsumeContext<SubscriptionsDeletedEvent> context)
    {
        var subscriptionIds = context.Message.SubscriptionIds;

        if (subscriptionIds.Count == 0)
            return;

        var operations = await commandRepository.UnlinkSubscriptions(subscriptionIds, context.CancellationToken);

        logger.LogInformation("[Subscriptions: {subscriptionIds}] Unlinked {count} operations.",
            string.Join(", ", subscriptionIds),
            operations.Count);

        foreach (var operation in operations)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                DeviceId = operation.DeviceId,
                OperationId = operation.Id,
                ChangeType = DeviceConfigurationChangeType.Operations,
                Change = DeviceChangeKind.Updated
            }, context.CancellationToken);
        }
    }
}
