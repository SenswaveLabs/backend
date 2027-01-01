using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Integration.DataTransfer.DataSourceState;
using Senswave.LiveUpdates.Api.Events.DataSources;
using Senswave.LiveUpdates.Api.Events.Homes;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Common;

namespace Senswave.EndTests.LiveUpdates.DataSources;

/// <summary>
/// DataSourceChangedEvent (REST driven) and HomeDataSourceTopologyChangedEvent.
/// </summary>
[Collection(LiveUpdatesTestDefaults.Collection)]
[Trait("Collection", "EndTest")]
public class DataSourceLiveEventsTests(BaseTestEnvironment factory) : BaseLiveEventsTest(factory)
{
    [Fact]
    public async Task UpdatingBrokerEmitsMetadataUpdateToOwner()
    {
        var brokerId = await PostBroker();
        var (client, _, updates) = await Connect();

        var response = await client.PatchAsync($"{Paths.BrokersPath}/{brokerId}",
            RequestFactory.CreatePatchBrokerRequest(name: $"Broker {Guid.NewGuid():N}"[..20]).Serialize());
        Assert.True(response.IsSuccessStatusCode);

        var payload = await updates.WaitFor(DataSourcesLiveEventNames.DataSourceMetadataUpdate, p => p.Has("dataSourceId", brokerId));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(payload);
    }

    [Fact]
    public async Task DeletingBrokerEmitsTopologyDeletedToOwner()
    {
        var brokerId = await PostBroker();
        var (client, _, updates) = await Connect();

        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{brokerId}");
        Assert.True(response.IsSuccessStatusCode);

        var payload = await updates.WaitFor(DataSourcesLiveEventNames.DataSourcesTopologyUpdate,
            p => p.Has("dataSourceId", brokerId) && p.Has("change", "Deleted"));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(payload);
    }

    [Fact]
    public async Task DeletingBrokerUsedByHomeEmitsHomeDataSourceDeleted()
    {
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var (client, _, updates) = await Connect(homeId: homeId);

        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{brokerId}");
        Assert.True(response.IsSuccessStatusCode);

        var payload = await updates.WaitFor(HomesLiveEventNames.HomeDataSourceUpdate,
            p => p.Has("homeId", homeId) && p.Has("change", "Deleted"));
        Assert.True(payload.Has("dataSourceId", brokerId));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(payload);
    }

    [Fact]
    public async Task CreatingAndDeletingSubscriptionEmitsSubscriptionsUpdates()
    {
        var brokerId = await PostBroker();
        var (client, _, updates) = await Connect();

        var create = await client.PostAsync(Paths.SubscribtionsPath(brokerId),
            RequestFactory.CreatePostSubscribtionRequest($"test/{Guid.NewGuid()}").Serialize());
        Assert.True(create.IsSuccessStatusCode);
        var subscriptionId = JsonSerializer.Deserialize<IdResponse>(await create.Content.ReadAsStringAsync())!.Id;

        var created = await updates.WaitFor(DataSourcesLiveEventNames.DataSourceSubscriptionsUpdate,
            p => p.Has("dataSourceId", brokerId) && p.Has("subscriptionId", subscriptionId) && p.Has("change", "Created"));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(created);

        var delete = await client.DeleteAsync(Paths.SubscribtionPath(brokerId, subscriptionId));
        Assert.True(delete.IsSuccessStatusCode);
        await updates.WaitFor(DataSourcesLiveEventNames.DataSourceSubscriptionsUpdate,
            p => p.Has("subscriptionId", subscriptionId) && p.Has("change", "Deleted"));
    }

    [Fact]
    public async Task RemovingAndAssigningHomeDataSourceEmitsHomeDataSourceUpdatesAndSwitchesSubscription()
    {
        var previousBrokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(previousBrokerId, homeId);
        await PrepareSubscribtion(previousBrokerId);
        var (client, _, updates) = await Connect(homeId: homeId);

        // remove: home data source deleted + all subscriptions of the old data source reset
        var delete = await client.DeleteAsync($"{Paths.HomesPath}/{homeId}/datasource");
        Assert.True(delete.IsSuccessStatusCode);
        var removed = await updates.WaitFor(HomesLiveEventNames.HomeDataSourceUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Deleted"));
        Assert.True(removed.Has("dataSourceId", previousBrokerId));
        await updates.WaitFor(DataSourcesLiveEventNames.DataSourceSubscriptionsUpdate,
            p => p.Has("dataSourceId", previousBrokerId) && p.Has("change", "Reset"));

        // assign: the connection now follows the new data source only
        var newBrokerId = await PostBroker();
        await PutBrokerForHome(newBrokerId, homeId);
        var assigned = await updates.WaitFor(HomesLiveEventNames.HomeDataSourceUpdate, p => p.Has("homeId", homeId) && p.Has("change", "Created"));
        Assert.True(assigned.Has("dataSourceId", newBrokerId));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(assigned);

        await PublishState(newBrokerId);
        await updates.WaitFor(DataSourcesLiveEventNames.DataSourceStateUpdate, p => p.Has("dataSourceId", newBrokerId));
        await PublishState(previousBrokerId);
        await updates.AssertNotReceived(DataSourcesLiveEventNames.DataSourceStateUpdate, p => p.Has("dataSourceId", previousBrokerId));
    }

    private async Task PublishState(Guid dataSourceId)
    {
        using var scope = Factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IPublishMessageBus>()
            .Publish(new DataSourceStateEvent { OccurredAtUtc = Time.GetUtcNow().UtcDateTime, DataSourceId = dataSourceId, State = "Stopped" });
    }
}
