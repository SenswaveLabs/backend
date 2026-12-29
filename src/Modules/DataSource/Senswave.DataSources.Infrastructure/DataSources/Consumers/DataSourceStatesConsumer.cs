using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.Integration.DataSource.States;

namespace Senswave.DataSources.Infrastructure.DataSources.Consumers;

internal sealed class DataSourceStatesConsumer(
    IBrokerQueryRepository repository,
    IClientProxy clientProxy,
    ILogger<DataSourceStatesConsumer> logger) : IConsumer<DataSourceStatesRequest>
{
    public async Task Consume(ConsumeContext<DataSourceStatesRequest> context)
    {
        var brokers = await repository.GetBrokers(context.Message.DataSourceReferenceIds, context.CancellationToken);

        if (brokers.Count == 0)
        {
            logger.LogWarning("[Count: {Count}] None of the data sources found.", context.Message.DataSourceReferenceIds.Count);
            await context.RespondAsync(new DataSourceStatesResponse());
            return;
        }

        var states = await clientProxy.ClientStates([.. brokers.Select(x => x.Id)], context.CancellationToken);

        var response = new DataSourceStatesResponse
        {
            DataSources = brokers
                .Select(broker => new DataSourceStateItem
                {
                    DataSourceReferenceId = broker.Id,
                    Name = broker.Name,
                    State = (states.IsSuccess
                        ? states.Data.GetValueOrDefault(broker.Id, ClientState.NotStarted)
                        : ClientState.NotStarted).ToString()
                })
                .ToList()
        };

        logger.LogInformation("[Count: {Count}] Deduced states of data sources.", response.DataSources.Count);
        await context.RespondAsync(response);
    }
}
