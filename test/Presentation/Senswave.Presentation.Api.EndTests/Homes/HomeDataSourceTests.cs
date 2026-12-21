namespace Senswave.Presentation.Api.EndTests.Homes;

/// <summary>
/// The broker that a home uses. The API refuses to set or remove it while the home has devices,
/// so this home has none.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class HomeDataSourceTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task HomeDataSource_SetAndRemove()
    {
        // Arrange
        var homeId = await CreateHome();
        var brokerName = NewName("broker");
        var brokerId = await CreateBroker(name: brokerName);

        // Act: set
        await AttachBroker(homeId, brokerId);

        // Assert: the home shows the broker, the list of homes its id
        var dataSource = (await ReadHome(homeId))["dataSource"];
        Assert.NotNull(dataSource);
        Assert.Equal(brokerId, dataSource["id"]?.GetValue<Guid>());
        Assert.Equal(brokerName, dataSource["name"]?.GetValue<string>());
        Assert.Equal(brokerId, (await ListedHome(homeId))["dataSourceId"]?.GetValue<Guid>());

        // Act: remove
        using var delete = await Owner.DeleteAsync($"{Paths.HomesPath}/{homeId}/datasource");

        // Assert
        await AssertStatus(HttpStatusCode.NoContent, delete);
        Assert.Null((await ReadHome(homeId))["dataSource"]);
        Assert.Null((await ListedHome(homeId))["dataSourceId"]);
    }

    private async Task<JsonObject> ReadHome(Guid homeId)
    {
        using var response = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        await AssertStatus(HttpStatusCode.OK, response);

        return await Read<JsonObject>(response);
    }

    private async Task<JsonObject> ListedHome(Guid homeId)
    {
        using var response = await Owner.GetAsync(Paths.HomesPath);
        await AssertStatus(HttpStatusCode.OK, response);

        var home = (await Read<JsonObject>(response))["items"]!.AsArray()
            .OfType<JsonObject>()
            .FirstOrDefault(item => item["id"]?.GetValue<Guid>() == homeId);

        Assert.True(home is not null, $"The list of homes does not show home {homeId}.");
        return home;
    }
}
