namespace Senswave.Presentation.Api.EndTests.Homes;

/// <summary>
/// What a guest of each sharing type and a stranger can do with a home. The API answers 400, not
/// 403, when an account lacks the right, and 400 to a stranger who reads, edits or deletes the
/// home and 404 to a stranger who lists its rooms, as the end-to-end tests of the Homes module assert.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class HomeAccessTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Theory]
    [InlineData("Display", HttpStatusCode.BadRequest, HttpStatusCode.BadRequest)]
    [InlineData("Manage", HttpStatusCode.NoContent, HttpStatusCode.Created)]
    public async Task Guest_HasTheAccessOfTheSharingType(string sharingType, HttpStatusCode patchStatus, HttpStatusCode createRoomStatus)
    {
        // Arrange
        var homeId = await CreateHome();
        await ShareHome(homeId, Fixture.Guest, sharingType);

        // Act
        using var read = await Guest.GetAsync($"{Paths.HomesPath}/{homeId}");
        using var rooms = await Guest.GetAsync($"{Paths.RoomsPath(homeId)}/display");
        using var patch = await Guest.PatchAsync(
            $"{Paths.HomesPath}/{homeId}",
            Json(new JsonObject { ["name"] = NewName("home") }));
        using var createRoom = await Guest.PostAsync(
            Paths.RoomsPath(homeId),
            Json(new JsonObject { ["name"] = NewName("room") }));

        // Assert: a room that the guest created goes with the home, which the tracker deletes
        await Assert.Status(HttpStatusCode.OK, read);
        await Assert.Status(HttpStatusCode.OK, rooms);
        await Assert.Status(patchStatus, patch);
        await Assert.Status(createRoomStatus, createRoom);
    }

    [Fact]
    public async Task Intruder_CannotReachTheHome()
    {
        // Arrange
        var name = NewName("home");
        var homeId = await CreateHome(name: name);

        // Act
        using var read = await Intruder.GetAsync($"{Paths.HomesPath}/{homeId}");
        using var patch = await Intruder.PatchAsync(
            $"{Paths.HomesPath}/{homeId}",
            Json(new JsonObject { ["name"] = NewName("home") }));
        using var delete = await Intruder.DeleteAsync($"{Paths.HomesPath}/{homeId}");
        using var rooms = await Intruder.GetAsync($"{Paths.RoomsPath(homeId)}/display");

        // Assert
        await Assert.Status(HttpStatusCode.BadRequest, read);
        await Assert.Status(HttpStatusCode.BadRequest, patch);
        await Assert.Status(HttpStatusCode.BadRequest, delete);
        await Assert.Status(HttpStatusCode.NotFound, rooms);

        using var ownerRead = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        var home = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, ownerRead);
        Assert.Equal(name, home["name"]?.GetValue<string>());
    }
}
