using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.DataSource.Events;
using Senswave.Integration.Homes.Events;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

/// <summary>
/// Detaches a deleted data source from the homes that used it.
/// </summary>
internal sealed class DataSourceDeletedConsumer(
    IHomeCommandRepository repository,
    IPublishMessageBus messageBus,
    ILogger<DataSourceDeletedConsumer> logger) : IConsumer<DataSourceDeletedEvent>
{
    public async Task Consume(ConsumeContext<DataSourceDeletedEvent> context)
    {
        var dataSourceId = context.Message.BrokerId;

        var homeIds = await repository.DeleteDataSourceFromHomes(dataSourceId, context.CancellationToken);

        logger.LogInformation("[DataSource: {dataSourceId}] Data source removed from {count} homes.", dataSourceId, homeIds.Count);

        foreach (var homeId in homeIds)
        {
            await messageBus.Publish(new HomeDataSourceTopologyChangedEvent
            {
                HomeId = homeId,
                PreviousDataSourceId = dataSourceId,
                Change = HomeChangeKind.Deleted
            }, context.CancellationToken);
        }
    }
}
