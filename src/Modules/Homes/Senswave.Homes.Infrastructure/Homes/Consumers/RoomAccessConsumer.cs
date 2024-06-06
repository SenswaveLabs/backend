using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.RoomAccess;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal class RoomAccessConsumer(IRoomRepository roomRepository) : IConsumer<RoomAccessRequest>
{
    private static RoomAccessResponse NotGranted() => new()
    {
        StatusCode = InternalRequestStatus.Failure
    };

    private static RoomAccessResponse Granted() => new()
    {
        StatusCode = InternalRequestStatus.Success
    };

    public async Task Consume(ConsumeContext<RoomAccessRequest> context)
    {
        var room = await roomRepository
            .GetRoomToHome(context.Message.RoomId, context.Message.HomeId, context.Message.UserId , context.CancellationToken);

        var response = NotGranted();

        if (room is not null)
            response = Granted();
        
        await context.RespondAsync(response);
    }
}