namespace Senswave.Presentation.Api.EndTests.DataSources;

/// <summary>
/// A broker belongs to one account. The API answers 404 to every other account, as the end-to-end
/// tests of the DataSources module assert, also to a guest of a home that uses the broker. Only
/// version 2 of the list of subscriptions answers 200, with an empty list.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class BrokerAccessTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Intruder_CannotReachTheBroker()
    {
        // Arrange: a subscription, so an empty list for the intruder shows that it is hidden
        var name = NewName("broker");
        var brokerId = await CreateBroker(name: name);
        var topic = NewTopic("access");
        using var subscribe = await Owner.PostAsync(
            Paths.SubscribtionsPath(brokerId),
            Json(new JsonObject { ["topic"] = topic }));
        await AssertStatus(HttpStatusCode.Created, subscribe);

        // Act
        using var read = await Intruder.GetAsync($"{Paths.BrokersPath}/{brokerId}");
        using var patch = await Intruder.PatchAsync(
            $"{Paths.BrokersPath}/{brokerId}",
            Json(new JsonObject { ["name"] = NewName("broker") }));
        using var delete = await Intruder.DeleteAsync($"{Paths.BrokersPath}/{brokerId}");
        using var subscriptionsV1 = await Intruder.GetAsync(Paths.SubscribtionsPath(brokerId));
        using var subscriptionsV2 = await Intruder.GetAsync(Paths.SubscribtionsPathV2(brokerId));
        using var createSubscription = await Intruder.PostAsync(
            Paths.SubscribtionsPath(brokerId),
            Json(new JsonObject { ["topic"] = NewTopic("access") }));
        using var clientState = await Intruder.GetAsync(Paths.ClientsPath(brokerId));

        // Assert
        await AssertStatus(HttpStatusCode.NotFound, read);
        await AssertStatus(HttpStatusCode.NotFound, patch);
        await AssertStatus(HttpStatusCode.NotFound, delete);
        await AssertStatus(HttpStatusCode.NotFound, subscriptionsV1);
        await AssertStatus(HttpStatusCode.OK, subscriptionsV2);
        Assert.Empty((await Read<JsonObject>(subscriptionsV2))["items"]!.AsArray());
        await AssertStatus(HttpStatusCode.NotFound, createSubscription);
        await AssertStatus(HttpStatusCode.NotFound, clientState);

        using var ownerRead = await Owner.GetAsync($"{Paths.BrokersPath}/{brokerId}");
        await AssertStatus(HttpStatusCode.OK, ownerRead);
        Assert.Equal(name, (await Read<JsonObject>(ownerRead))["name"]?.GetValue<string>());

        using var ownerSubscriptions = await Owner.GetAsync(Paths.SubscribtionsPath(brokerId));
        await AssertStatus(HttpStatusCode.OK, ownerSubscriptions);
        var topics = (await Read<JsonObject>(ownerSubscriptions))["items"]!.AsArray()
            .Select(item => item!["topic"]?.GetValue<string>())
            .ToList();
        Assert.Equal([topic], topics);
    }

    [Fact]
    public async Task Guest_CannotReadTheBrokerOfASharedHome()
    {
        // Arrange: the guest may manage the home, the highest right a sharing gives
        var homeId = await CreateHome();
        var brokerId = await CreateBroker();
        await AttachBroker(homeId, brokerId);
        await ShareHome(homeId, Fixture.Guest, "Manage");

        // Act
        using var read = await Guest.GetAsync($"{Paths.BrokersPath}/{brokerId}");

        // Assert
        await AssertStatus(HttpStatusCode.NotFound, read);
    }
}
