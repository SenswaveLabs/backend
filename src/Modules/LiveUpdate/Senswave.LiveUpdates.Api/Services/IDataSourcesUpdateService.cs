
namespace Senswave.LiveUpdates.Api.Services;

public interface IDataSourcesUpdateService
{
    Task UpdateDataSourceState(Guid dataSourceId, string state, CancellationToken cancellationToken);
}
