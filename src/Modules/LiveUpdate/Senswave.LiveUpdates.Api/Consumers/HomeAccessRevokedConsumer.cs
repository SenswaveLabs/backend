using Senswave.Integration.Homes.Events;
using Senswave.LiveUpdates.Api.Services.Subscriptions;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class HomeAccessRevokedConsumer(
    IActiveLiveUpdatesSubscriptionService subscriptions) : IConsumer<HomeAccessRevokedEvent>
{
    public Task Consume(ConsumeContext<HomeAccessRevokedEvent> context) => context.Message.HomeDeleted
        ? subscriptions.RevokeHomeAccess(context.Message.HomeId, context.CancellationToken)
        : subscriptions.RevokeHomeAccess(context.Message.HomeId, context.Message.UserId, context.CancellationToken);
}
