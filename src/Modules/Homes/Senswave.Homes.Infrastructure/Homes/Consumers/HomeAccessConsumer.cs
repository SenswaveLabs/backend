using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.HomeAccess;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

public class HomeAccessConsumer(IHomeSharingRepository repository) : IConsumer<HomeAccessRequest>
{
    public async Task Consume(ConsumeContext<HomeAccessRequest> context)
    {
        var canRead = await repository.UserCanReadHome(context.Message.UserId, context.Message.HomeId);

        var response = new HomeAccessResponse
        {
            IsGranted = canRead,
            HasBroker = true  // TODO: Change it to checking in database if home has got broker
        };

        await context.RespondAsync(response);
    }
}
