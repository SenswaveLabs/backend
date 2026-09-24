using Senswave.LiveUpdates.Api.Events.Homes;
using Senswave.LiveUpdates.EndTests.Extensions;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.LiveUpdates.EndTests.Homes;

/// <summary>
/// HomeDataSourceTopologyChangedEvent published by PATCH home with "dataSourceId".
/// </summary>
[Collection(GlobalUsings.LiveUpdatesCollection)]
[Trait("Collection", "EndTest")]
public class HomePatchDataSourceLiveEventsTests(BaseTestEnvironment factory) : BaseLiveEventsTest(factory)
{
    [Fact]
    public async Task PatchingHomeDataSourceEmitsHomeDataSourceUpdates()
    {
        var firstBrokerId = await PostBroker();
        var secondBrokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(firstBrokerId, homeId);
        var (client, _, updates) = await Connect(homeId: homeId);

        // switch to another data source
        var switched = await PatchDataSource(client, homeId, secondBrokerId);
        Assert.True(switched.IsSuccessStatusCode);
        var updated = await updates.WaitFor(HomesLiveEventNames.HomeDataSourceUpdate,
            p => p.Has("homeId", homeId) && p.Has("change", "Updated"));
        Assert.True(updated.Has("dataSourceId", secondBrokerId));
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(updated);

        // clear the data source
        var cleared = await PatchDataSource(client, homeId, null);
        Assert.True(cleared.IsSuccessStatusCode);
        var deleted = await updates.WaitFor(HomesLiveEventNames.HomeDataSourceUpdate,
            p => p.Has("homeId", homeId) && p.Has("change", "Deleted"));
        Assert.True(deleted.Has("dataSourceId", secondBrokerId));
    }

    [Fact]
    public async Task PatchingHomeWithoutDataSourceFieldDoesNotEmitHomeDataSourceUpdate()
    {
        var homeId = await PostHomeWithBroker();
        var (client, _, updates) = await Connect(homeId: homeId);

        var response = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", RequestFactory.CreatePatchHome(name: $"Renamed {Guid.NewGuid():N}"[..20]).Serialize());
        Assert.True(response.IsSuccessStatusCode);

        await updates.WaitFor(HomesLiveEventNames.HomeMetadataUpdate, p => p.Has("homeId", homeId));
        await updates.AssertNotReceived(HomesLiveEventNames.HomeDataSourceUpdate, p => p.Has("homeId", homeId));
    }

    private static Task<HttpResponseMessage> PatchDataSource(HttpClient client, Guid homeId, Guid? dataSourceId)
    {
        var request = RequestFactory.CreatePatchHome();
        request["dataSourceId"] = dataSourceId is null ? null : JsonValue.Create(dataSourceId.Value);
        return client.PatchAsync($"{Paths.HomesPath}/{homeId}", request.Serialize());
    }
}
