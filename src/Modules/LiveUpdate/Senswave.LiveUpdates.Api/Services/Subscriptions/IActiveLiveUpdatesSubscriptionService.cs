namespace Senswave.LiveUpdates.Api.Services.Subscriptions;

public interface IActiveLiveUpdatesSubscriptionService
{
    void Track(string connectionId, Guid userId, Guid homeId, IReadOnlyCollection<string> groupNames);
    void Untrack(string connectionId);
    Task SetSubscriptionAsync(string connectionId, Guid userId, Guid homeId, IReadOnlyCollection<string> groupNames, CancellationToken cancellationToken);
    Task UntrackAsync(string connectionId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<string>> ApplyDeviceTopologyChange(Guid homeId, Guid deviceId, bool isDeleted, CancellationToken cancellationToken);
    Task ApplyDataSourceTopologyChange(Guid homeId, Guid? previousDataSourceId, Guid? currentDataSourceId, CancellationToken cancellationToken);
    Task RevokeHomeAccess(Guid homeId, Guid userId, CancellationToken cancellationToken);
    Task RevokeHomeAccess(Guid homeId, CancellationToken cancellationToken);
}
