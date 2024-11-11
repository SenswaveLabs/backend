using MassTransit;
using Senswave.Homes.Domain.Homes.Entities.Sharing;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

public class HomeAccessConsumer(IHomeSharingRepository repository) : IConsumer<HomeAccessRequest>
{
    public async Task Consume(ConsumeContext<HomeAccessRequest> context)
    {
        var accessType = ToHomeSharingType(context.Message.SharingType);
        
        var accessGranted = await 
            repository.UserCanReadHome(context.Message.UserId, context.Message.HomeId, accessType, context.CancellationToken);
        var hasBroker = await repository.HomeHasBroker(context.Message.HomeId);
        
        await context.RespondAsync(Response(hasBroker, accessGranted));
    }
    
    private static HomeAccessResponse Response(bool hasBroker, bool accessGranted) => new()
    {
        HasBroker = hasBroker,
        StatusCode = accessGranted ? InternalRequestStatus.Success : InternalRequestStatus.Failure
    };

    private static HomeSharingType? ToHomeSharingType(string enumType) => enumType switch
    {
        "Get" => HomeSharingType.Get,
        "Manage" => HomeSharingType.Manage,
        _ => null
    };
}
