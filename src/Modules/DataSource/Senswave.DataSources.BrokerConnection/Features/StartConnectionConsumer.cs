using MassTransit;
using Senswave.Integration.DataSource.BrokerConnection.Start;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.BrokerConnection.Features;

public class StartConnectionConsumer : IConsumer<StartBrokerConnectionRequest>
{
    public async Task Consume(ConsumeContext<StartBrokerConnectionRequest> context)
    {


        var response = new StartBrokerConnectionResponse() 
        {
            StatusCode = InternalRequestStatus.Success,
        };

        await context.RespondAsync(response);
    }
}
