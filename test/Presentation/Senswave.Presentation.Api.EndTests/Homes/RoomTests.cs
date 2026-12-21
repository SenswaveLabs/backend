namespace Senswave.Presentation.Api.EndTests.Homes;

[Trait("Collection", "EnvironmentTests")]
public class RoomTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Room_Lifecycle()
    {
        // Arrange
        var homeId = await CreateHome();
        var name = NewName("room");
        var newName = NewName("room");

        // Act: create
        var roomId = await CreateRoom(homeId, name);

        // Assert: the room and the list of rooms show it
        Assert.Equal(name, await ReadName(homeId, roomId));
        using var display = await Owner.GetAsync($"{Paths.RoomsPath(homeId)}/display");
        await AssertStatus(HttpStatusCode.OK, display);
        var rooms = (await Read<JsonObject>(display))["items"]!.AsArray();
        Assert.Contains(rooms, room => room!["id"]!.GetValue<Guid>() == roomId);

        // Act: rename
        using var patch = await Owner.PatchAsync(Paths.RoomPath(homeId, roomId), Json(new JsonObject { ["name"] = newName }));

        // Assert
        await AssertStatus(HttpStatusCode.NoContent, patch);
        Assert.Equal(newName, await ReadName(homeId, roomId));

        // Act: delete
        using var delete = await Owner.DeleteAsync(Paths.RoomPath(homeId, roomId));

        // Assert
        await AssertStatus(HttpStatusCode.NoContent, delete);
        using var read = await Owner.GetAsync(Paths.RoomPath(homeId, roomId));
        await AssertStatus(HttpStatusCode.NotFound, read);
    }

    private async Task<string?> ReadName(Guid homeId, Guid roomId)
    {
        using var response = await Owner.GetAsync(Paths.RoomPath(homeId, roomId));
        await AssertStatus(HttpStatusCode.OK, response);

        return (await Read<JsonObject>(response))["name"]?.GetValue<string>();
    }
}
