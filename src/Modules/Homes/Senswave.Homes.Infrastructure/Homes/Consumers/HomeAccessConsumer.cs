using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

public class HomeAccessConsumer(IHomeSharingRepository repository) : IConsumer<HomeAccessRequest>
{
    private static HomeAccessResponse Response(bool hasBroker, bool accessGranted) => new()
    {
        HasBroker = hasBroker,
        StatusCode = accessGranted ? InternalRequestStatus.Success : InternalRequestStatus.Failure
    };

    public async Task Consume(ConsumeContext<HomeAccessRequest> context)
    {
        var accessGranted = await repository.UserCanReadHome(context.Message.UserId, context.Message.HomeId);
        var hasBroker = await repository.HomeHasBroker(context.Message.HomeId);
        await context.RespondAsync(Response(hasBroker, accessGranted));
    }
}
