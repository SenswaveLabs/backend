using Microsoft.AspNetCore.SignalR;
using Senswave.LiveUpdates.Api.Events;
using Senswave.LiveUpdates.Api.Events.Devices;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using System.Collections.Concurrent;
using System.Text.Json;

namespace Senswave.LiveUpdates.Api.Services.Subscriptions;

/// <summary>
/// Authoritative, instance-local subscription snapshot. Every group mutation
/// for a connection runs under its gate, so Initialize, topology updates,
/// revocation and disconnect cannot interleave their remove/add sequences.
/// A distributed registry/backplane is required before scaling API instances.
/// </summary>
public sealed class ActiveLiveUpdatesSubscriptionService(
    IHubContext<LiveUpdatesHub, ILiveUpdatesHub> hubContext,
    ILogger<ActiveLiveUpdatesSubscriptionService> logger) : IActiveLiveUpdatesSubscriptionService
{
    private readonly ConcurrentDictionary<string, Subscription> _subscriptions = new();

    public void Track(string connectionId, Guid userId, Guid homeId, IReadOnlyCollection<string> groupNames) =>
        _subscriptions.AddOrUpdate(connectionId,
            _ => new Subscription(userId, homeId, groupNames),
            (_, current) => { current.Set(userId, homeId, groupNames); return current; });

    public async Task SetSubscriptionAsync(string connectionId, Guid userId, Guid homeId, IReadOnlyCollection<string> groupNames, CancellationToken cancellationToken)
    {
        var subscription = _subscriptions.GetOrAdd(connectionId, _ => new Subscription(userId, homeId, []));
        await subscription.Gate.WaitAsync(cancellationToken);
        try
        {
            var desired = groupNames.ToHashSet(StringComparer.Ordinal);
            foreach (var groupName in subscription.GroupNames.Except(desired).ToList())
            {
                await hubContext.Groups.RemoveFromGroupAsync(connectionId, groupName, cancellationToken);
                subscription.GroupNames.Remove(groupName);
            }
            foreach (var groupName in desired.Except(subscription.GroupNames).ToList())
            {
                await hubContext.Groups.AddToGroupAsync(connectionId, groupName, cancellationToken);
                subscription.GroupNames.Add(groupName);
            }
            subscription.Set(userId, homeId, desired);
        }
        finally { subscription.Gate.Release(); }
    }

    public void Untrack(string connectionId) => _ = UntrackAsync(connectionId, CancellationToken.None);

    public async Task UntrackAsync(string connectionId, CancellationToken cancellationToken)
    {
        if (!_subscriptions.TryGetValue(connectionId, out var subscription)) return;
        await subscription.Gate.WaitAsync(cancellationToken);
        try
        {
            foreach (var groupName in subscription.GroupNames.ToList())
            {
                await hubContext.Groups.RemoveFromGroupAsync(connectionId, groupName, cancellationToken);
                subscription.GroupNames.Remove(groupName);
            }
            _subscriptions.TryRemove(new KeyValuePair<string, Subscription>(connectionId, subscription));
        }
        finally { subscription.Gate.Release(); }
    }

    public async Task<IReadOnlyCollection<string>> ApplyDeviceTopologyChange(Guid homeId, Guid deviceId, bool isDeleted, CancellationToken cancellationToken)
    {
        List<string> connectionIds = [];
        var groupName = deviceId.ToDevicesGroupName();
        foreach (var item in _subscriptions.Where(item => item.Value.HomeId == homeId).ToList())
        {
            if (await MutateGroups(item.Key, item.Value, homeId, isDeleted ? [] : [groupName], isDeleted ? [groupName] : [], cancellationToken))
                connectionIds.Add(item.Key);
        }
        return connectionIds;
    }

    public async Task ApplyDataSourceTopologyChange(Guid homeId, Guid? previousDataSourceId, Guid? currentDataSourceId, CancellationToken cancellationToken)
    {
        var removes = previousDataSourceId.HasValue && previousDataSourceId != currentDataSourceId ? new[] { previousDataSourceId.Value.ToDataSourcesGroupName() } : [];
        var adds = currentDataSourceId.HasValue && currentDataSourceId != previousDataSourceId ? new[] { currentDataSourceId.Value.ToDataSourcesGroupName() } : [];
        foreach (var item in _subscriptions.Where(item => item.Value.HomeId == homeId).ToList())
        {
            if (await MutateGroups(item.Key, item.Value, homeId, adds, removes, cancellationToken))
                await NotifyTopologyChanged(item.Key, homeId);
        }
    }

    public async Task RevokeHomeAccess(Guid homeId, Guid userId, CancellationToken cancellationToken)
        => await RevokeHomeAccess(homeId, userId, false, cancellationToken);

    public async Task RevokeHomeAccess(Guid homeId, CancellationToken cancellationToken)
        => await RevokeHomeAccess(homeId, Guid.Empty, true, cancellationToken);

    private async Task RevokeHomeAccess(Guid homeId, Guid userId, bool allUsers, CancellationToken cancellationToken)
    {
        List<Exception>? errors = null;
        foreach (var item in _subscriptions.Where(item => item.Value.HomeId == homeId && (allUsers || item.Value.UserId == userId)).ToList())
        {
            var subscription = item.Value;
            await subscription.Gate.WaitAsync(cancellationToken);
            try
            {
                if (subscription.HomeId != homeId || (!allUsers && subscription.UserId != userId))
                    continue;

                foreach (var groupName in subscription.GroupNames.ToList())
                {
                    try
                    {
                        await hubContext.Groups.RemoveFromGroupAsync(item.Key, groupName, cancellationToken);
                        subscription.GroupNames.Remove(groupName);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "[ConnectionId: {ConnectionId}] [Group: {Group}] Failed to remove group during revocation.", item.Key, groupName);
                        (errors ??= []).Add(ex);
                    }
                }

                if (subscription.GroupNames.Count == 0)
                {
                    _subscriptions.TryRemove(new KeyValuePair<string, Subscription>(item.Key, subscription));
                }

                try
                {
                    await hubContext.Clients.Client(item.Key).Update(DevicesLiveEventNames.HomeAccessRevoked,
                        JsonSerializer.SerializeToNode(new HomeAccessRevokedLiveEvent(homeId), LiveEventSerialization.Options)!);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "[ConnectionId: {ConnectionId}] Failed to send HomeAccessRevoked notification.", item.Key);
                    (errors ??= []).Add(ex);
                }
            }
            finally { subscription.Gate.Release(); }
        }
        logger.LogInformation("[UserId: {UserId}] [HomeId: {HomeId}] Live update access revoked.", allUsers ? null : userId, homeId);

        if (errors is { Count: > 0 })
        {
            throw new AggregateException("Failed to completely revoke live updates access.", errors);
        }
    }

    private async Task<bool> MutateGroups(string connectionId, Subscription subscription, Guid expectedHomeId, IReadOnlyCollection<string> adds, IReadOnlyCollection<string> removes, CancellationToken cancellationToken)
    {
        await subscription.Gate.WaitAsync(cancellationToken);
        try
        {
            if (subscription.HomeId != expectedHomeId)
                return false;

            foreach (var groupName in removes.Where(subscription.GroupNames.Contains).ToList())
            {
                await hubContext.Groups.RemoveFromGroupAsync(connectionId, groupName, cancellationToken);
                subscription.GroupNames.Remove(groupName);
            }
            foreach (var groupName in adds.Where(group => !subscription.GroupNames.Contains(group)).ToList())
            {
                await hubContext.Groups.AddToGroupAsync(connectionId, groupName, cancellationToken);
                subscription.GroupNames.Add(groupName);
            }
            return true;
        }
        finally { subscription.Gate.Release(); }
    }

    private Task NotifyTopologyChanged(string connectionId, Guid homeId) => hubContext.Clients.Client(connectionId).Update(
        DevicesLiveEventNames.DevicesTopologyUpdate,
        JsonSerializer.SerializeToNode(new DevicesTopologyUpdatedLiveEvent(homeId), LiveEventSerialization.Options)!);

    private sealed class Subscription(Guid userId, Guid homeId, IEnumerable<string> groupNames)
    {
        public SemaphoreSlim Gate { get; } = new(1, 1);
        public Guid UserId { get; private set; } = userId;
        public Guid HomeId { get; private set; } = homeId;
        public HashSet<string> GroupNames { get; } = new(groupNames, StringComparer.Ordinal);
        public void Set(Guid nextUserId, Guid nextHomeId, IEnumerable<string> nextGroups)
        {
            UserId = nextUserId;
            HomeId = nextHomeId;
            GroupNames.Clear();
            GroupNames.UnionWith(nextGroups);
        }
    }
}
