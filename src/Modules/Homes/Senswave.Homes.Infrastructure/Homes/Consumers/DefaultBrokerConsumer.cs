using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.DefaultBrokerId;
using Senswave.Integration.Homes.GetHome;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal class DefaultBrokerConsumer(IHomeRepository repository) : IConsumer<DefaultBrokerRequest>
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
            response.StatusCode = DefaultBrokerStatusCode.Success;
        }
        

        await context.RespondAsync(response);
    }
}