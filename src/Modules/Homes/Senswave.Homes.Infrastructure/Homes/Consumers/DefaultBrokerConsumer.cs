using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.ShareHomes.Enums;
using Senswave.Homes.Domain.ShareHomes.Repositories;
using Senswave.Integration.Homes.HomeDefaultBroker;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal class DefaultBrokerConsumer(
    IHomeRepository repository,
    IHomeSharingRepository sharingRepository) 
    : IConsumer<DefaultBrokerRequest>
{
    private static DefaultBrokerResponse BrokerNotFound => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = Error.Failure("BrokerNotFound", "Failed to find broker by subscription id.")
    };

    private static DefaultBrokerResponse SuccessResponse(Guid brokerId) => new()
    {
        DataSourceId = brokerId,
        StatusCode = InternalRequestStatus.Success
    };

    public async Task Consume(ConsumeContext<DefaultBrokerRequest> context)
    {
        var home = await repository.GetHome(context.Message.UserId, context.Message.HomeId, context.CancellationToken);

        if (home is null)
        {
            var homeSharing = await sharingRepository.GetHomeSharingByHomeAndUser(context.Message.HomeId,
                context.Message.UserId, HomeSharingType.Get, context.CancellationToken);

            if (homeSharing == null)
            {
                await context.RespondAsync(BrokerNotFound);
                return;
            }

            home = homeSharing.Home;
        }

        await context.RespondAsync(SuccessResponse(home.DataSourceId ?? Guid.Empty));
    }
}