using Microsoft.AspNetCore.SignalR.Client;
using Senswave.LiveUpdates.Api.Events.Homes;
using Senswave.LiveUpdates.EndTests.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using System.Text.Json.Nodes;

namespace Senswave.LiveUpdates.EndTests.Homes;

[Collection(GlobalUsings.LiveUpdatesCollection)]
[Trait("Collection", "EndTest")]
public class HomesUpdatesTests(BaseTestEnvironment factory) : BaseSignalRFeatureTest(factory)
{
    [Fact]
    public async Task OwnerReceivesHomeTopologyWithoutInitializeAndRestAlreadyContainsHome()
    {
        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());
        var update = new TaskCompletionSource<JsonObject>(TaskCreationOptions.RunContinuationsAsynchronously);
        connection.On<string, JsonObject>("Update", (updateType, data) =>
        {
            if (updateType == HomesLiveEventNames.HomesTopologyUpdate)
                update.TrySetResult(data);
        });
        await connection.StartAsync();

        var homeId = await PostHome();
        var payload = await update.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(homeId.ToString(), payload["homeId"]?.ToString());
        Assert.Equal("Created", payload["change"]?.ToString());
        Assert.NotNull(payload["eventId"]);
        Assert.Null(payload["targetUserIds"]);

        var restResponse = await client.GetAsync($"{Paths.HomesPath}/{homeId}");
        Assert.True(restResponse.IsSuccessStatusCode);
    }

    [Fact]
    public async Task ActiveHomeConnectionReceivesRoomInvalidationAndRestAlreadyContainsRoom()
    {
        var (client, connection, _, homeId, _) = await InitializeSignalR();
        var update = new TaskCompletionSource<JsonObject>(TaskCreationOptions.RunContinuationsAsynchronously);
        connection.On<string, JsonObject>("Update", (updateType, data) =>
        {
            if (updateType == HomesLiveEventNames.HomeRoomsUpdate)
                update.TrySetResult(data);
        });

        var roomId = await PostRoom(homeId);
        var payload = await update.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(homeId.ToString(), payload["homeId"]?.ToString());
        Assert.Equal(roomId.ToString(), payload["roomId"]?.ToString());
        Assert.Equal("Created", payload["change"]?.ToString());

        var restResponse = await client.GetAsync(Paths.RoomPath(homeId, roomId));
        Assert.True(restResponse.IsSuccessStatusCode);
    }
}
