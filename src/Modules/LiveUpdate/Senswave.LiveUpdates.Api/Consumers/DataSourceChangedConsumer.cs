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
            "[DataSource: {dataSourceId}][Event: {eventId}] Sent {resource} {change} update.",
            context.Message.DataSourceId,
            context.Message.EventId,
            context.Message.Resource,
            context.Message.Change);
    }
}
