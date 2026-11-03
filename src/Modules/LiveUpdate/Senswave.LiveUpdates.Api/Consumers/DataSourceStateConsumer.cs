using Senswave.Integration.DataTransfer.DataSourceState;
using Senswave.LiveUpdates.Api.Services.DataSourcesUpdates;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class DataSourceStateConsumer(
    IDataSourcesUpdateService service,
    ILogger<DataSourceStateConsumer> logger) : IConsumer<DataSourceStateEvent>
{
    public async Task Consume(ConsumeContext<DataSourceStateEvent> context)
    {
        await service.UpdateDataSourceState(context.Message, context.CancellationToken);

        logger.LogInformation("[DataSource: {dataSourceId}][Event: {eventId}] Sent Data Source state update: {state}",
            context.Message.DataSourceId,
            context.Message.EventId,
            context.Message.State);
    }
}
