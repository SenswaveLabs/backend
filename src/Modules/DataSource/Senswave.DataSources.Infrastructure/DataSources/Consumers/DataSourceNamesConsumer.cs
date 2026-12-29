using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.Names;

namespace Senswave.DataSources.Infrastructure.DataSources.Consumers;

internal sealed class DataSourceNamesConsumer(
    IBrokerQueryRepository repository,
    ILogger<DataSourceNamesConsumer> logger) : IConsumer<DataSourceNamesRequest>
{
    public async Task Consume(ConsumeContext<DataSourceNamesRequest> context)
    {
        var names = await repository.GetBrokerNames(context.Message.DataSourceIds, context.CancellationToken);

        logger.LogInformation("[Count: {Count}] Found names of data sources.", names.Count);

        await context.RespondAsync(new DataSourceNamesResponse
        {
            DataSources = [.. names.Select(x => new DataSourceNameItem { DataSourceId = x.Key, Name = x.Value })]
        });
    }
}
