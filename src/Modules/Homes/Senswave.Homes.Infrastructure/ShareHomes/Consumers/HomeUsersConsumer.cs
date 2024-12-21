using MassTransit;
using Senswave.Homes.Domain.ShareHomes.Extensions;
using Senswave.Homes.Domain.ShareHomes.Repositories;
using Senswave.Integration.Homes.HomeUsers;

namespace Senswave.Homes.Infrastructure.ShareHomes.Consumers;

public sealed class HomeUsersConsumer(IHomeSharingQueryRepository repository) : IConsumer<HomeUsersRequest>
{
    public async Task Consume(ConsumeContext<HomeUsersRequest> context)
    {
        var users = await repository.GetSharingUsers(context.Message.HomeId, context.CancellationToken);

        var response = new HomeUsersResponse
        {
            Users = users.Select(x => new HomeUsersResponse.HomeUser
            {
                UserId = x.UserId,
                HomeSharingType = x.SharingType.FromHomeSharingType()
            }).ToList()
        };

        await context.RespondAsync(response);
    }
}
