namespace Senswave.Presentation.Api.EndTests.DataSources;

[Trait("Collection", "EnvironmentTests")]
public class BrokerTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Broker_Lifecycle()
    {
        // Arrange
        var name = NewName("broker");
        var newName = NewName("broker");

        // Act: create
        var brokerId = await CreateBroker(name: name);

        // Assert: the broker shows what was sent; the API keeps no credentials and answers none
        var broker = await ReadBroker(brokerId);
        Assert.Equal(name, broker["name"]?.GetValue<string>());
        Assert.Equal(Settings.Mqtt.HostForWorker, broker["url"]?.GetValue<string>());
        Assert.Equal(Settings.Mqtt.PortForWorker, broker["port"]?.GetValue<int>());
        Assert.Equal("MqttV5", broker["protocolVersion"]?.GetValue<string>());
        Assert.False(broker["useTls"]?.GetValue<bool>());
        Assert.StartsWith($"{Settings.RunPrefix}client-", broker["clientName"]?.GetValue<string>());
        Assert.Null(broker["username"]);
        Assert.Null(broker["password"]);

        Assert.Contains(brokerId, await ListedBrokerIds(Paths.BrokersPath));
        Assert.Contains(brokerId, await ListedBrokerIds(Paths.BrokersPathV2));

        // Act: rename
        using var patch = await Owner.PatchAsync(
            $"{Paths.BrokersPath}/{brokerId}",
            Json(new JsonObject { ["name"] = newName }));

        // Assert
        await AssertStatus(HttpStatusCode.NoContent, patch);
        Assert.Equal(newName, (await ReadBroker(brokerId))["name"]?.GetValue<string>());

        // Act: delete
        using var delete = await Owner.DeleteAsync($"{Paths.BrokersPath}/{brokerId}");

        // Assert: a broker that is gone reads as 404, the same as a broker of another account
        await AssertStatus(HttpStatusCode.NoContent, delete);
        using var read = await Owner.GetAsync($"{Paths.BrokersPath}/{brokerId}");
        await AssertStatus(HttpStatusCode.NotFound, read);
    }

    private async Task<JsonObject> ReadBroker(Guid brokerId)
    {
        using var response = await Owner.GetAsync($"{Paths.BrokersPath}/{brokerId}");
        await AssertStatus(HttpStatusCode.OK, response);

        return await Read<JsonObject>(response);
    }

    private async Task<IReadOnlyList<Guid>> ListedBrokerIds(string path)
    {
        using var response = await Owner.GetAsync(path);
        await AssertStatus(HttpStatusCode.OK, response);

        return (await Read<JsonObject>(response))["items"]!.AsArray()
            .Select(item => item!["id"]!.GetValue<Guid>())
            .ToList();
    }
}
