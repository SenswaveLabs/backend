using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.Access;
using Senswave.Integration.Homes.AccessGranted;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

public class HomeAccessConsumer(IHomeSharingRepository repository) : IConsumer<HomeAccessRequest>
{
    public async Task Consume(ConsumeContext<HomeAccessRequest> context)
    {
        var canRead = await repository.UserCanReadHome(context.Message.UserId, context.Message.HomeId);

        var response = new HomeAccessResponse
        {
            IsGranted = canRead,
        };

        await context.RespondAsync(response);
    }
}
