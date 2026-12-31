namespace Senswave.Presentation.Api.EndTests.Devices;

[Trait("Collection", "EnvironmentTests")]
public class DataPointTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task DataPoint_Lifecycle()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateBooleanOperation(deviceId);
        var topic = NewTopic("datapoint");

        // Act
        using var create = await Owner.PostAsync(
            Paths.DataPointsPath,
            Json(new JsonObject { ["homeId"] = home.HomeId, ["topic"] = topic }));

        // Assert: no device uses the new data point
        var created = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.Created, create);
        var dataPointId = created["id"]!.GetValue<Guid>();
        AssertDataPoint(await ReadDataPoint(dataPointId), dataPointId, topic, home.BrokerId, null);
        AssertDataPoint(await FindDataPoint(home.HomeId, dataPointId), dataPointId, topic, home.BrokerId, null);

        // Act: an operation of the device takes the data point
        using var link = await Owner.PatchAsync(
            $"{Paths.OperationsPath}/{operationId}",
            Json(new JsonObject { ["dataPointId"] = dataPointId }));

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, link);
        AssertDataPoint(await ReadDataPoint(dataPointId), dataPointId, topic, home.BrokerId, deviceId);
        AssertDataPoint(await FindDataPoint(home.HomeId, dataPointId), dataPointId, topic, home.BrokerId, deviceId);
    }

    private Task<JsonObject> ReadDataPoint(Guid dataPointId) => ReadJson($"{Paths.DataPointsPath}/{dataPointId}");

    private async Task<JsonObject> FindDataPoint(Guid homeId, Guid dataPointId)
        => Assert.Single(
            await ReadItems($"{Paths.DataPointsPath}?homeId={homeId}"),
            item => item["id"]?.GetValue<Guid>() == dataPointId);

    private static void AssertDataPoint(JsonObject dataPoint, Guid id, string topic, Guid dataSourceId, Guid? deviceId)
    {
        Assert.Equal(id, dataPoint["id"]?.GetValue<Guid>());
        Assert.Equal(topic, dataPoint["topic"]?.GetValue<string>());
        Assert.Equal(dataSourceId, dataPoint["dataSourceId"]?.GetValue<Guid>());
        Assert.Equal(deviceId, dataPoint["deviceId"]?.GetValue<Guid>());
    }
}
