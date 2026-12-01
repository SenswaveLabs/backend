using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.Sharings.Enums;
using Senswave.Integration.Homes.AccessibleHomes;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class AccessibleHomesConsumer(HomesContext context) : IConsumer<AccessibleHomesRequest>
{
    public async Task Consume(ConsumeContext<AccessibleHomesRequest> consumeContext)
    {
        var userId = consumeContext.Message.UserId;
        var homeId = consumeContext.Message.HomeId;

        var ownedHomes = await context.Homes
            .Where(home => home.OwnerId == userId)
            .Where(home => homeId == null || home.Id == homeId)
            .Select(home => new AccessibleHome
            {
                Id = home.Id,
                Name = home.Name,
                Icon = home.Icon,
                Rooms = home.Rooms
                    .OrderBy(room => room.Name)
                    .ThenBy(room => room.Id)
                    .Select(room => new AccessibleRoom { Id = room.Id, Name = room.Name })
                    .ToList(),
                IsOwner = true,
                CanManage = true
            })
            .AsNoTracking()
            .ToListAsync(consumeContext.CancellationToken);

        var sharedHomes = await context.HomeSharings
            .Where(sharing => sharing.UserId == userId && sharing.SharingType >= HomeSharingType.Display)
            .Where(sharing => homeId == null || sharing.HomeId == homeId)
            .Select(sharing => new AccessibleHome
            {
                Id = sharing.HomeId,
                Name = sharing.Home.Name,
                Icon = sharing.Home.Icon,
                Rooms = sharing.Home.Rooms
                    .OrderBy(room => room.Name)
                    .ThenBy(room => room.Id)
                    .Select(room => new AccessibleRoom { Id = room.Id, Name = room.Name })
                    .ToList(),
                IsOwner = false,
                CanManage = sharing.SharingType >= HomeSharingType.Manage
            })
            .AsNoTracking()
            .ToListAsync(consumeContext.CancellationToken);

        var items = ownedHomes
            .Concat(sharedHomes)
            .GroupBy(home => home.Id)
            .Select(group => group.OrderByDescending(home => home.IsOwner).ThenByDescending(home => home.CanManage).First())
            .OrderBy(home => home.Name)
            .ThenBy(home => home.Id)
            .ToList();

        await consumeContext.RespondAsync(new AccessibleHomesResponse { Items = items });
    }
}
