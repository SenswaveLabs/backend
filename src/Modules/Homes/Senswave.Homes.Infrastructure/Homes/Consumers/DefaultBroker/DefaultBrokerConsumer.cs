using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.DefaultBroker;

namespace Senswave.Homes.Infrastructure.Homes.Consumers.DefaultBroker;

internal class DefaultBrokerConsumer(IHomeRepository repository): IConsumer<DefaultBrokerRequest>
{
    public async Task Consume(ConsumeContext<DefaultBrokerRequest> context)
    {
        var request = context.Message;

        var home = await repository.GetHome(request.UserId, request.HomeId, context.CancellationToken);
        // Every exceptions will be handle in handlers that needs this informations


        var response = new DefaultBrokerResponse();

        if (home != null)
        {
            response.DefaultBrokerId = home.DefaultBrokerId;
            response.IsCorrect = true;
        }

        await context.RespondAsync<DefaultBrokerResponse>(response);
    }
}