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
        await AssertStatus(HttpStatusCode.Created, create);
        var subscriptionId = (await Read<JsonObject>(create))["id"]!.GetValue<Guid>();

        var listed = await ListSubscriptions(Paths.SubscribtionsPath(brokerId));
        Assert.Contains(listed, item => item.Id == subscriptionId && item.Topic == topic);
        listed = await ListSubscriptions(Paths.SubscribtionsPathV2(brokerId));
        Assert.Contains(listed, item => item.Id == subscriptionId && item.Topic == topic);

        // Act: delete
        using var delete = await Owner.DeleteAsync(Paths.SubscribtionPath(brokerId, subscriptionId));

        // Assert: version 1 answers 404 for a broker without subscriptions, version 2 an empty list
        await AssertStatus(HttpStatusCode.NoContent, delete);
        using var listV1 = await Owner.GetAsync(Paths.SubscribtionsPath(brokerId));
        await AssertStatus(HttpStatusCode.NotFound, listV1);
        Assert.DoesNotContain(await ListSubscriptions(Paths.SubscribtionsPathV2(brokerId)), item => item.Id == subscriptionId);
    }

    private async Task<IReadOnlyList<(Guid Id, string? Topic)>> ListSubscriptions(string path)
    {
        using var response = await Owner.GetAsync(path);
        await AssertStatus(HttpStatusCode.OK, response);

        return (await Read<JsonObject>(response))["items"]!.AsArray()
            .Select(item => (item!["id"]!.GetValue<Guid>(), item["topic"]?.GetValue<string>()))
            .ToList();
    }
}
