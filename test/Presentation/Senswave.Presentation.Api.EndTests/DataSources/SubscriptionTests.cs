namespace Senswave.Presentation.Api.EndTests.DataSources;

[Trait("Collection", "EnvironmentTests")]
public class SubscriptionTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Subscription_Lifecycle()
    {
        // Arrange: the subscriptions go with the broker, which the tracker deletes
        var brokerId = await CreateBroker();
        var topic = NewTopic("subscription");

        // Act: create
        using var create = await Owner.PostAsync(
            Paths.SubscribtionsPath(brokerId),
            Json(new JsonObject { ["topic"] = topic }));

        // Assert: both versions list it
        var created = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.Created, create);
        var subscriptionId = created["id"]!.GetValue<Guid>();

        var listed = await ListSubscriptions(Paths.SubscribtionsPath(brokerId));
        Assert.Contains(listed, item => item.Id == subscriptionId && item.Topic == topic);
        listed = await ListSubscriptions(Paths.SubscribtionsPathV2(brokerId));
        Assert.Contains(listed, item => item.Id == subscriptionId && item.Topic == topic);

        // Act: delete
        using var delete = await Owner.DeleteAsync(Paths.SubscribtionPath(brokerId, subscriptionId));

        // Assert: version 1 answers 404 for a broker without subscriptions, version 2 an empty list
        await Assert.Status(HttpStatusCode.NoContent, delete);
        using var listV1 = await Owner.GetAsync(Paths.SubscribtionsPath(brokerId));
        await Assert.Status(HttpStatusCode.NotFound, listV1);
        Assert.DoesNotContain(await ListSubscriptions(Paths.SubscribtionsPathV2(brokerId)), item => item.Id == subscriptionId);
    }

    [Fact]
    public async Task Subscription_DeleteWhileAnOperationUsesIt()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateBooleanOperation(deviceId);
        var widgetId = await CreateWidget(operationId, "Switch");
        var operation = $"{Paths.OperationsPathV2}/{operationId}";
        var subscriptionId = (await ReadJson(operation))["dataPointId"]!.GetValue<Guid>();

        // Act: delete
        using var delete = await Owner.DeleteAsync(Paths.SubscribtionPath(home.BrokerId, subscriptionId));

        // Assert: the operation stays without a data point
        await Assert.Status(HttpStatusCode.NoContent, delete);
        Assert.Null((await ReadJson(operation))["dataPointId"]);

        // Act: an action on the operation
        using var action = await Owner.PostAsync(
            $"{Paths.WidgetsPath}/{widgetId}/action",
            Json(new JsonObject { ["value"] = true }));

        // Assert
        var problem = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.Conflict, action);
        Assert.Contains(problem["errors"]!.AsArray(), error => error!["code"]?.GetValue<string>() == "OperationNotLinked");
    }

    private async Task<IReadOnlyList<(Guid Id, string? Topic)>> ListSubscriptions(string path)
    {
        using var response = await Owner.GetAsync(path);
        return (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response))["items"]!.AsArray()
            .Select(item => (item!["id"]!.GetValue<Guid>(), item["topic"]?.GetValue<string>()))
            .ToList();
    }
}
