using Microsoft.EntityFrameworkCore;
using Senswave.Integration.Homes.HomeDetails;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class HomeDetailsConsumer(HomesContext context) : IConsumer<HomeDetailsRequest>
{
    public async Task Consume(ConsumeContext<HomeDetailsRequest> consumeContext)
    {
        var homeId = consumeContext.Message.HomeId;

        var home = await context.Homes
            .Where(home => home.Id == homeId)
            .Select(home => new HomeDetails
            {
                Id = home.Id,
                Name = home.Name,
                Icon = home.Icon,
                Rooms = home.Rooms
                    .OrderBy(room => room.Name)
                    .ThenBy(room => room.Id)
                    .Select(room => new HomeDetailsRoom { Id = room.Id, Name = room.Name })
                    .ToList()
            })
            .AsNoTracking()
            .FirstOrDefaultAsync(consumeContext.CancellationToken);

        await consumeContext.RespondAsync(new HomeDetailsResponse { Home = home });
    }
}
