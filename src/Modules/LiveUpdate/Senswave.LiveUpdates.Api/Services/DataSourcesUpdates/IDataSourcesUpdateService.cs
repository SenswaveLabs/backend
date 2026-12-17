using Senswave.Integration.DataSource.Events;
using Senswave.Integration.DataTransfer.DataSourceState;

namespace Senswave.LiveUpdates.Api.Services.DataSourcesUpdates;

public interface IDataSourcesUpdateService
{
    Task UpdateDataSource(DataSourceChangedEvent update, CancellationToken cancellationToken);
    Task UpdateDataSourceState(DataSourceStateEvent update, CancellationToken cancellationToken);
    Task UpdateDataSourceSessions(DataSourceSessionChangedEvent update, CancellationToken cancellationToken);
}
