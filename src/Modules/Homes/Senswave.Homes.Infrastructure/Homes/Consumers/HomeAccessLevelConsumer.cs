using Microsoft.EntityFrameworkCore;
using Senswave.Abstractions.Access;
using Senswave.Homes.Domain.Sharings.Enums;
using Senswave.Integration.Homes.HomeAccessLevel;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class HomeAccessLevelConsumer(HomesContext context) : IConsumer<HomeAccessLevelRequest>
{
    public async Task Consume(ConsumeContext<HomeAccessLevelRequest> consumeContext)
    {
        var userId = consumeContext.Message.UserId;
        var homeId = consumeContext.Message.HomeId;
        var cancellationToken = consumeContext.CancellationToken;

        var isOwner = await context.Homes
            .AnyAsync(home => home.Id == homeId && home.OwnerId == userId, cancellationToken);

        var access = AccessLevel.Owner;
        if (!isOwner)
        {
            var sharing = await context.HomeSharings
                .Where(sharing => sharing.HomeId == homeId && sharing.UserId == userId)
                .Select(sharing => (HomeSharingType?)sharing.SharingType)
                .OrderByDescending(sharingType => sharingType)
                .FirstOrDefaultAsync(cancellationToken);

            access = sharing switch
            {
                >= HomeSharingType.Manage => AccessLevel.Manage,
                >= HomeSharingType.Display => AccessLevel.Display,
                _ => AccessLevel.None
            };
        }

        await consumeContext.RespondAsync(new HomeAccessLevelResponse { Access = access });
    }
}
