namespace Senswave.Presentation.Api.EndTests.Homes;

/// <summary>
/// The broker that a home uses. Setting one is allowed only when the home has no broker.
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

        // Assert: v2 shows the id and the name, and the state has its own endpoint
        using var homeV2 = await Owner.GetAsync($"{Paths.HomesPathV2}/{homeId}");
        var dataSourceV2 = Assert.Single((await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, homeV2))["dataSources"]!.AsArray())!;
        Assert.Equal(brokerId, dataSourceV2["id"]?.GetValue<Guid>());
        Assert.Equal(brokerName, dataSourceV2["name"]?.GetValue<string>());

        using var state = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}/datasources");
        var stateBody = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, state);
        Assert.Equal("NotStarted", stateBody["state"]?.GetValue<string>());
        var dataSourceState = Assert.Single(stateBody["dataSources"]!.AsArray())!;
        Assert.Equal(brokerId, dataSourceState["id"]?.GetValue<Guid>());
        Assert.Equal("NotStarted", dataSourceState["state"]?.GetValue<string>());

        // Act: remove
        using var delete = await Owner.DeleteAsync($"{Paths.HomesPath}/{homeId}/datasource");

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, delete);
        Assert.Null((await ReadHome(homeId))["dataSource"]);
        Assert.Null((await ListedHome(homeId))["dataSourceId"]);

        // Act: remove again
        using var secondDelete = await Owner.DeleteAsync($"{Paths.HomesPath}/{homeId}/datasource");

        // Assert
        await Assert.Status(HttpStatusCode.NotFound, secondDelete);
    }

    [Fact]
    public async Task HomeDataSource_RemoveWhileDevicesUseIt()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateBooleanOperation(deviceId);

        // Act
        using var delete = await Owner.DeleteAsync($"{Paths.HomesPath}/{home.HomeId}/datasource");

        // Assert: the home has no broker, and the operation stays without a data point
        await Assert.Status(HttpStatusCode.NoContent, delete);
        Assert.Null((await ReadHome(home.HomeId))["dataSource"]);
        Assert.Null((await ReadJson($"{Paths.OperationsPathV2}/{operationId}"))["dataPointId"]);
    }

    private async Task<JsonObject> ReadHome(Guid homeId)
    {
        using var response = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        return await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response);
    }

    private async Task<JsonObject> ListedHome(Guid homeId)
    {
        using var response = await Owner.GetAsync(Paths.HomesPath);
        var home = (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response))["items"]!.AsArray()
            .OfType<JsonObject>()
            .FirstOrDefault(item => item["id"]?.GetValue<Guid>() == homeId);

        Assert.True(home is not null, $"The list of homes does not show home {homeId}.");
        return home;
    }
}
