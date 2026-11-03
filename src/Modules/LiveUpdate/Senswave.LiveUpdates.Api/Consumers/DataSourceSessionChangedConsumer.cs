using Senswave.Integration.DataSource.Events;
using Senswave.LiveUpdates.Api.Services.DataSourcesUpdates;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class DataSourceSessionChangedConsumer(
    IDataSourcesUpdateService service) : IConsumer<DataSourceSessionChangedEvent>
{
    public Task Consume(ConsumeContext<DataSourceSessionChangedEvent> context) =>
        service.UpdateDataSourceSessions(context.Message, context.CancellationToken);
}
