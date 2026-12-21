namespace Senswave.Presentation.Api.EndTests.Upgrade;

/// <summary>
/// The two phases of an upgrade check. CI runs the first phase on the published version, replaces
/// the containers with the new version on the same database and runs the second phase. The data of
/// the first phase has to survive. Unlike the other tests, the first phase tracks nothing for
/// deletion: the second phase does the cleaning, and the first phase sweeps what a failed run left.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class UpgradeTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    // The two values differ, so a check of the known value proves that the change survived.
    private const string KnownTheme = "highcontrast";
    private const string NeutralTheme = "default";

    private string HomeName => $"{Settings.UpgradePrefix}home";
    private string RoomName => $"{Settings.UpgradePrefix}room";
    private string NewRoomName => $"{Settings.UpgradePrefix}room-renamed";
    private string BrokerName => $"{Settings.UpgradePrefix}broker";
    private string ClientName => $"{Settings.UpgradePrefix}client";
    private string Topic => $"{Settings.Mqtt.TopicPrefix}upgrade/state";

    [Fact]
    [Trait("Phase", "BeforeUpgrade")]
    public async Task BeforeUpgrade_CreatesTheDataSet()
    {
        // Arrange: full cleaning, the owner goes first so its homes are gone before the others leave
        // them; the sweep deletes the homes before the brokers they use
        var brokerHost = UpgradeBrokerHost();
        foreach (var name in new[] { BrokerName, ClientName })
        {
            if (name.Length > MaxNameLength)
                throw new InvalidOperationException($"The name '{name}' is longer than {MaxNameLength} characters. Use a shorter upgrade prefix.");
        }

        foreach (var session in new[] { Fixture.Owner, Fixture.Guest, Fixture.Intruder })
            await Sweeper.DeleteByPrefix(session.Client, Settings.UpgradePrefix);

        // Act
        using var createHome = await Owner.PostAsync(Paths.HomesPath, Json(new JsonObject
        {
            ["name"] = HomeName,
            ["icon"] = "home-outline",
            ["latitude"] = 50,
            ["longitude"] = 20,
        }));
        await AssertStatus(HttpStatusCode.Created, createHome);
        var homeId = (await Read<JsonObject>(createHome))["id"]!.GetValue<Guid>();

        using var createRoom = await Owner.PostAsync(
            Paths.RoomsPath(homeId),
            Json(new JsonObject { ["name"] = RoomName }));
        await AssertStatus(HttpStatusCode.Created, createRoom);

        await ShareHome(homeId, Fixture.Guest, "Display");

        using var setTheme = await Owner.PatchAsync(
            $"{Paths.UsersPath}/settings",
            Json(new JsonObject { ["theme"] = KnownTheme }));
        await AssertStatus(HttpStatusCode.NoContent, setTheme);

        // The broker has no running client: the second phase starts it on the new version.
        using var createBroker = await Owner.PostAsync(Paths.BrokersPath, Json(new JsonObject
        {
            ["name"] = BrokerName,
            ["url"] = brokerHost,
            ["clientName"] = ClientName,
            ["port"] = Settings.Mqtt.PortForWorker,
            ["protocolVersion"] = "MqttV5",
            ["useTls"] = false,
            ["username"] = Settings.Mqtt.Username,
            ["password"] = Settings.Mqtt.Password,
        }));
        await AssertStatus(HttpStatusCode.Created, createBroker);
        var brokerId = (await Read<JsonObject>(createBroker))["id"]!.GetValue<Guid>();

        using var createSubscription = await Owner.PostAsync(
            Paths.SubscribtionsPath(brokerId),
            Json(new JsonObject { ["topic"] = Topic }));
        await AssertStatus(HttpStatusCode.Created, createSubscription);

        using var attach = await Owner.PutAsync(
            $"{Paths.HomesPath}/{homeId}/datasource",
            Json(new JsonObject { ["brokerId"] = brokerId }));
        await AssertStatus(HttpStatusCode.NoContent, attach);

        // Assert
        using var read = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        await AssertStatus(HttpStatusCode.OK, read);
        var home = await Read<JsonObject>(read);
        Assert.Equal(HomeName, home["name"]?.GetValue<string>());
        Assert.Equal(brokerId, home["dataSource"]?["id"]?.GetValue<Guid>());
        Assert.Contains(await ReadRoomNames(homeId), name => name == RoomName);
        Assert.Equal(KnownTheme, await ReadTheme());
        Assert.Contains(Topic, await ReadTopics(Paths.SubscribtionsPathV2(brokerId)));
    }

    [Fact]
    [Trait("Phase", "AfterUpgrade")]
    public async Task AfterUpgrade_TheDataSetSurvived()
    {
        // Arrange
        var brokerHost = UpgradeBrokerHost();
        var homeId = await FindHomeId(Paths.HomesPath);
        var brokerId = await FindBrokerId();

        // The neutral value is set even when an assertion below fails.
        Tracker.Add("restore user settings", async () =>
        {
            using var restore = await Owner.PatchAsync(
                $"{Paths.UsersPath}/settings",
                Json(new JsonObject { ["theme"] = NeutralTheme }));
            await AssertStatus(HttpStatusCode.NoContent, restore);
        });

        // A client left running by a failed assertion is stopped. The next first phase deletes the rest.
        Tracker.Add($"client of broker {brokerId}", () => BrokerClients.StopIfRunning(Owner, brokerId));

        // Assert: both versions of the API list the home, the room and the sharing are there
        Assert.Equal(homeId, await FindHomeId(Paths.HomesPathV2));
        using var read = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        await AssertStatus(HttpStatusCode.OK, read);
        Assert.Equal(brokerId, (await Read<JsonObject>(read))["dataSource"]?["id"]?.GetValue<Guid>());
        Assert.Contains(await ReadRoomNames(homeId), name => name == RoomName);
        Assert.NotNull(await FindSharing(homeId, Settings.Guest.Email));

        // Assert: the guest reads the home, the intruder cannot reach it (the API answers 400)
        using var guestRead = await Guest.GetAsync($"{Paths.HomesPath}/{homeId}");
        await AssertStatus(HttpStatusCode.OK, guestRead);
        using var intruderRead = await Intruder.GetAsync($"{Paths.HomesPath}/{homeId}");
        await AssertStatus(HttpStatusCode.BadRequest, intruderRead);

        // Assert: the setting of the first phase is still there
        Assert.Equal(KnownTheme, await ReadTheme());

        // Assert: the broker reads with its address, both versions list its subscription
        using var readBroker = await Owner.GetAsync($"{Paths.BrokersPath}/{brokerId}");
        await AssertStatus(HttpStatusCode.OK, readBroker);
        var broker = await Read<JsonObject>(readBroker);
        Assert.Equal(brokerHost, broker["url"]?.GetValue<string>());
        Assert.Equal(Settings.Mqtt.PortForWorker, broker["port"]?.GetValue<int>());
        Assert.Contains(Topic, await ReadTopics(Paths.SubscribtionsPath(brokerId)));
        Assert.Contains(Topic, await ReadTopics(Paths.SubscribtionsPathV2(brokerId)));

        // Act: the new worker connects with the broker that the old version wrote. The helpers
        // assert 204 and wait until the status says connected, then that no client runs.
        await StartClient(brokerId);
        await StopClient(brokerId);

        // Act: edit the room
        var roomId = await FindRoomId(homeId, RoomName);
        using var rename = await Owner.PatchAsync(
            Paths.RoomPath(homeId, roomId),
            Json(new JsonObject { ["name"] = NewRoomName }));

        // Assert
        await AssertStatus(HttpStatusCode.NoContent, rename);
        using var renamed = await Owner.GetAsync(Paths.RoomPath(homeId, roomId));
        await AssertStatus(HttpStatusCode.OK, renamed);
        Assert.Equal(NewRoomName, (await Read<JsonObject>(renamed))["name"]?.GetValue<string>());

        // Act: delete the home
        using var delete = await Owner.DeleteAsync($"{Paths.HomesPath}/{homeId}");

        // Assert: the API answers 400 for a home that the account does not own, also a deleted one
        await AssertStatus(HttpStatusCode.NoContent, delete);
        using var readDeleted = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        await AssertStatus(HttpStatusCode.BadRequest, readDeleted);

        // Act: delete the broker, which the API allows only when no home uses it
        using var deleteBroker = await Owner.DeleteAsync($"{Paths.BrokersPath}/{brokerId}");

        // Assert
        await AssertStatus(HttpStatusCode.NoContent, deleteBroker);
        using var readDeletedBroker = await Owner.GetAsync($"{Paths.BrokersPath}/{brokerId}");
        await AssertStatus(HttpStatusCode.NotFound, readDeletedBroker);
    }

    // The API allows one broker for each address, and this broker stays while the other tests run.
    private string UpgradeBrokerHost()
    {
        var host = Settings.Mqtt.UpgradeHostForWorker;
        Assert.True(
            host is not null,
            $"Set {EnvironmentSettings.MqttUpgradeHostForWorkerName} to a second name of the MQTT broker, which the upgrade broker uses.");

        return host;
    }

    private async Task<Guid> FindBrokerId()
    {
        // Version 2 answers an empty list when the account has no broker.
        using var response = await Owner.GetAsync($"{Paths.BrokersPathV2}?page=1&size=100");
        await AssertStatus(HttpStatusCode.OK, response);

        var broker = (await Read<JsonObject>(response))["items"]!.AsArray()
            .OfType<JsonObject>()
            .FirstOrDefault(item => item["name"]?.GetValue<string>() == BrokerName);

        Assert.True(broker is not null, "The broker of the upgrade data set is missing. Run the tests with Phase=BeforeUpgrade first.");
        return broker["id"]!.GetValue<Guid>();
    }

    private async Task<IReadOnlyList<string?>> ReadTopics(string path)
    {
        using var response = await Owner.GetAsync(path);
        await AssertStatus(HttpStatusCode.OK, response);

        return (await Read<JsonObject>(response))["items"]!.AsArray()
            .OfType<JsonObject>()
            .Select(item => item["topic"]?.GetValue<string>())
            .ToList();
    }

    private async Task<Guid> FindHomeId(string listPath)
    {
        using var response = await Owner.GetAsync($"{listPath}?page=1&size=100");

        // The API answers 404 when the account has no home.
        if (response.StatusCode != HttpStatusCode.NotFound)
        {
            await AssertStatus(HttpStatusCode.OK, response);

            var home = (await Read<JsonObject>(response))["items"]!.AsArray()
                .OfType<JsonObject>()
                .FirstOrDefault(item => item["name"]?.GetValue<string>() == HomeName);

            if (home is not null)
                return home["id"]!.GetValue<Guid>();
        }

        Assert.Fail("The upgrade data set is missing. Run the tests with Phase=BeforeUpgrade first.");
        return Guid.Empty;
    }

    private async Task<IReadOnlyList<JsonObject>> ReadRooms(Guid homeId)
    {
        using var response = await Owner.GetAsync($"{Paths.RoomsPath(homeId)}/display");
        await AssertStatus(HttpStatusCode.OK, response);

        return (await Read<JsonObject>(response))["items"]!.AsArray().OfType<JsonObject>().ToList();
    }

    private async Task<IReadOnlyList<string?>> ReadRoomNames(Guid homeId) =>
        (await ReadRooms(homeId)).Select(room => room["name"]?.GetValue<string>()).ToList();

    private async Task<Guid> FindRoomId(Guid homeId, string name)
    {
        var room = (await ReadRooms(homeId)).FirstOrDefault(item => item["name"]?.GetValue<string>() == name);
        Assert.True(room is not null, $"Home {homeId} has no room '{name}'.");

        return room["id"]!.GetValue<Guid>();
    }

    private async Task<string?> ReadTheme()
    {
        using var response = await Owner.GetAsync(Paths.UsersPath);
        await AssertStatus(HttpStatusCode.OK, response);

        return (await Read<JsonObject>(response))["theme"]?.GetValue<string>();
    }
}
