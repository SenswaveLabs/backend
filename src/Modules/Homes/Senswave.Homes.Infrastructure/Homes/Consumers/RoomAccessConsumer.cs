using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.RoomAccess;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal class RoomAccessConsumer(IRoomRepository roomRepository) : IConsumer<RoomAccessRequest>
{
    public async Task Consume(ConsumeContext<RoomAccessRequest> context)
    {
        var message = context.Message;
        
        var room = await roomRepository
            .GetRoomToHome(message.RoomId, message.HomeId, message.UserId , context.CancellationToken);

        var response = new RoomAccessResponse
        {
            IsGranted = false
        };
        
        if (room is not null && room.Home.Id == context.Message.HomeId)
        {
            response.IsGranted = true;
        }

        await context.RespondAsync(response);
    }
}