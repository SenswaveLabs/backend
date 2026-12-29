using Senswave.Integration.DataSource.Events;
using Senswave.LiveUpdates.Api.Services.DataSourcesUpdates;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class DataSourceChangedConsumer(
    IDataSourcesUpdateService service,
    ILogger<DataSourceChangedConsumer> logger) : IConsumer<DataSourceChangedEvent>
{
    public async Task Consume(ConsumeContext<DataSourceChangedEvent> context)
    {
        await service.UpdateDataSource(context.Message, context.CancellationToken);

        logger.LogInformation(
            "[DataSourceId: {DataSourceId}] [EventId: {EventId}] [Resource: {Resource}] [Change: {Change}] Data source update sent.",
            context.Message.DataSourceId,
            context.Message.EventId,
            context.Message.Resource,
            context.Message.Change);
    }
}
