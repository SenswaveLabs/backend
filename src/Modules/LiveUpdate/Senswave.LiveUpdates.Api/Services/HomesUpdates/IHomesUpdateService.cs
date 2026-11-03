using Senswave.Integration.Homes.Events;

namespace Senswave.LiveUpdates.Api.Services.HomesUpdates;

public interface IHomesUpdateService
{
    Task UpdateHome(HomeChangedEvent update, CancellationToken cancellationToken);
    Task UpdateHomeDataSource(HomeDataSourceTopologyChangedEvent update, CancellationToken cancellationToken);
}
