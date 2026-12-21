namespace Senswave.Presentation.Api.EndTests.Homes;

[Trait("Collection", "EnvironmentTests")]
public class HomeTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Home_Lifecycle()
    {
        // Arrange
        var name = NewName("home");
        var newName = NewName("home");

        // Act: create
        var homeId = await CreateHome(name: name);

        // Assert: the home and both lists show it
        Assert.Equal(name, await ReadName(homeId));
        Assert.Contains(homeId, await ListedHomeIds(Paths.HomesPath));
        Assert.Contains(homeId, await ListedHomeIds(Paths.HomesPathV2));

        // Act: rename
        using var patch = await Owner.PatchAsync($"{Paths.HomesPath}/{homeId}", Json(new JsonObject { ["name"] = newName }));

        // Assert
        await AssertStatus(HttpStatusCode.NoContent, patch);
        Assert.Equal(newName, await ReadName(homeId));

        // Act: the current home is computed from the homes of the account; it stores nothing
        using var current = await Owner.GetAsync($"{Paths.HomesPath}/current");

        // Assert
        await AssertStatus(HttpStatusCode.OK, current);

        // Act: delete
        using var delete = await Owner.DeleteAsync($"{Paths.HomesPath}/{homeId}");

        // Assert: the API answers 400 for a home that the account does not own, also a deleted one
        await AssertStatus(HttpStatusCode.NoContent, delete);
        using var read = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        await AssertStatus(HttpStatusCode.BadRequest, read);
    }

    [Fact]
    public async Task HomeIcons_AreListed()
    {
        // Act
        using var response = await Owner.GetAsync($"{Paths.HomesPath}/icons");

        // Assert
        await AssertStatus(HttpStatusCode.OK, response);
        Assert.NotEmpty(await Read<JsonArray>(response));
    }

    private async Task<string?> ReadName(Guid homeId)
    {
        using var response = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        await AssertStatus(HttpStatusCode.OK, response);

        return (await Read<JsonObject>(response))["name"]?.GetValue<string>();
    }

    private async Task<IReadOnlyList<Guid>> ListedHomeIds(string path)
    {
        using var response = await Owner.GetAsync(path);
        await AssertStatus(HttpStatusCode.OK, response);

        return (await Read<JsonObject>(response))["items"]!.AsArray()
            .Select(item => item!["id"]!.GetValue<Guid>())
            .ToList();
    }
}
