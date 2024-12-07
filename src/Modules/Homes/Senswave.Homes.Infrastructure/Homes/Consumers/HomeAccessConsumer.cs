using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.ShareHomes.Enums;
using Senswave.Homes.Domain.ShareHomes.Extensions;
using Senswave.Homes.Domain.ShareHomes.Repositories;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class HomeAccessConsumer(
    IHomeSharingQueryRepository repository, 
    ILogger<HomeAccessConsumer> logger) : IConsumer<HomeAccessRequest>
{
    public async Task Consume(ConsumeContext<HomeAccessRequest> context)
    {
        var accessType = context.Message.SharingType.ToHomeSharingType();

        if (accessType == HomeSharingType.Invalid || accessType == HomeSharingType.Empty)
        {
            logger.LogError("Invalid sharing type: {sharingType}", context.Message.SharingType);
            await context.RespondAsync(Response(false, false));
            return;
        }

        var accessGranted = await repository
            .UserCanReadHome(context.Message.UserId, context.Message.HomeId, accessType, context.CancellationToken);

        var hasBroker = await repository.HomeHasBroker(context.Message.HomeId, context.CancellationToken);
        
        await context.RespondAsync(Response(hasBroker, accessGranted));
    }

    private static HomeAccessResponse Response(bool hasBroker, bool accessGranted) => new()
    {
        HasBroker = hasBroker,
        StatusCode = accessGranted ? InternalRequestStatus.Success : InternalRequestStatus.Failure
    };
}
