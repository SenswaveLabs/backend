using MassTransit;
using Senswave.Homes.Domain.Rooms.Repositories;
using Senswave.Integration.Homes.RoomAccess;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Rooms.Consumers;

public class RoomAccessConsumer(IRoomQueryRepository repository) : IConsumer<RoomAccessRequest>
{
    public async Task Consume(ConsumeContext<RoomAccessRequest> context)
    {
        var exists = await repository.RoomExistsInHome(context.Message.RoomId, context.Message.HomeId, context.CancellationToken);

        var response = exists ? BaseInternalResponse.Success() : BaseInternalResponse.Failure();

        await context.RespondAsync<RoomAccessResponse>(response);
    }
}