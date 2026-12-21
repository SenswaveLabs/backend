using System.Text;

namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Base class of the tests that call a running environment. It gives each test the signed-in
/// clients of the fixture, a new anonymous client and a tracker that deletes what the test created.
/// </summary>
[Collection(EnvironmentCollection.Name)]
public abstract partial class EnvironmentTest(EnvironmentFixture fixture, ITestOutputHelper output) : IAsyncLifetime
{
    internal const int MaxNameLength = 29;

    private readonly Lazy<HttpClient> _anonymous = new(fixture.CreateAnonymousClient);

    protected EnvironmentFixture Fixture { get; } = fixture;
    protected EnvironmentSettings Settings => Fixture.Settings;
    protected HttpClient Owner => Fixture.Owner.Client;
    protected HttpClient Guest => Fixture.Guest.Client;
    protected HttpClient Intruder => Fixture.Intruder.Client;
    protected HttpClient Anonymous => _anonymous.Value;
    protected ITestOutputHelper Output { get; } = output;
    protected ResourceTracker Tracker { get; } = new();

    public virtual Task InitializeAsync() => Task.CompletedTask;

    public virtual async Task DisposeAsync()
    {
        foreach (var failure in await Tracker.DeleteAll())
            Output.WriteLine(failure);

        if (_anonymous.IsValueCreated)
            _anonymous.Value.Dispose();
    }

    /// <summary>
    /// A unique name that the sweep recognizes: the run prefix, the kind and 6 hex characters.
    /// </summary>
    protected string NewName(string kind)
    {
        var name = $"{Settings.RunPrefix}{kind}-{Guid.NewGuid():N}"[..(Settings.RunPrefix.Length + kind.Length + 7)];
        if (name.Length > MaxNameLength)
            throw new InvalidOperationException($"The name '{name}' is longer than {MaxNameLength} characters.");

        return name;
    }

    /// <summary>
    /// Creates a home and registers its delete in <see cref="Tracker"/>. The rooms, sharings and
    /// invitations of the home go with it.
    /// </summary>
    protected async Task<Guid> CreateHome(HttpClient? client = null, string? name = null)
    {
        var creator = client ?? Owner;

        using var response = await creator.PostAsync(Paths.HomesPath, Json(new JsonObject
        {
            ["name"] = name ?? NewName("home"),
            ["icon"] = "home-outline",
            ["latitude"] = 50,
            ["longitude"] = 20,
        }));

        await AssertStatus(HttpStatusCode.Created, response);
        var homeId = (await Read<JsonObject>(response))["id"]!.GetValue<Guid>();

        Tracker.Add($"home {homeId}", () => DeleteIfPresent(creator, $"{Paths.HomesPath}/{homeId}", HomeGone));
        return homeId;
    }

    /// <summary>
    /// Creates a room in a home and registers its delete in <see cref="Tracker"/>.
    /// </summary>
    protected async Task<Guid> CreateRoom(Guid homeId, string? name = null, HttpClient? client = null)
    {
        var creator = client ?? Owner;

        using var response = await creator.PostAsync(
            Paths.RoomsPath(homeId),
            Json(new JsonObject { ["name"] = name ?? NewName("room") }));

        await AssertStatus(HttpStatusCode.Created, response);
        var roomId = (await Read<JsonObject>(response))["id"]!.GetValue<Guid>();

        Tracker.Add($"room {roomId}", () => DeleteIfPresent(creator, Paths.RoomPath(homeId, roomId), RoomGone));
        return roomId;
    }

    /// <summary>
    /// The owner invites <paramref name="friend"/> to the home and the friend accepts. Returns the
    /// id of the sharing. The sharing goes with the home, so it has no entry in <see cref="Tracker"/>.
    /// </summary>
    protected async Task<Guid> ShareHome(Guid homeId, ApiSession friend, string sharingType)
    {
        using var invite = await Owner.PostAsync($"{Paths.HomesPath}/sharings", Json(new JsonObject
        {
            ["homeId"] = homeId,
            ["friendEmail"] = friend.Account.Email,
            ["sharingType"] = sharingType,
        }));
        await AssertStatus(HttpStatusCode.Created, invite);
        var password = (await Read<JsonObject>(invite))["password"]!.GetValue<string>();

        using var accept = await friend.Client.PutAsync(
            $"{Paths.HomesPath}/sharings",
            Json(new JsonObject { ["password"] = password }));
        await AssertStatus(HttpStatusCode.NoContent, accept);

        var sharing = await FindSharing(homeId, friend.Account.Email);
        Assert.True(sharing is not null, $"The sharings of home {homeId} do not list {friend.Account.Email}.");
        return sharing["sharingId"]!.GetValue<Guid>();
    }

    /// <summary>
    /// The sharing of the home with the account <paramref name="email"/>, as the owner sees it, or null.
    /// </summary>
    protected async Task<JsonObject?> FindSharing(Guid homeId, string email)
    {
        using var response = await Owner.GetAsync($"{Paths.HomesPath}/sharings?homeId={homeId}");
        await AssertStatus(HttpStatusCode.OK, response);

        return (await Read<JsonObject>(response))["items"]!.AsArray()
            .OfType<JsonObject>()
            .FirstOrDefault(item => string.Equals(
                item["friendEmail"]?.GetValue<string>(), email, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// A unique topic under the topic prefix: <c>{prefix}{kind}/{8 hex characters}</c>.
    /// </summary>
    protected string NewTopic(string kind) => $"{Settings.Mqtt.TopicPrefix}{kind}/{Guid.NewGuid().ToString("N")[..8]}";

    /// <summary>
    /// Creates a broker that points to the MQTT broker of the settings, as the worker reaches it, and
    /// registers in <see cref="Tracker"/> a delete that first stops its client.
    /// </summary>
    protected async Task<Guid> CreateBroker(HttpClient? client = null, string? name = null)
    {
        var creator = client ?? Owner;
        var mqtt = Settings.Mqtt;

        using var response = await creator.PostAsync(Paths.BrokersPath, Json(new JsonObject
        {
            ["name"] = name ?? NewName("broker"),
            ["url"] = mqtt.HostForWorker,
            ["clientName"] = NewName("client"),
            ["port"] = mqtt.PortForWorker,
            ["protocolVersion"] = "MqttV5",
            ["useTls"] = false,
            ["username"] = mqtt.Username,
            ["password"] = mqtt.Password,
        }));

        await AssertStatus(HttpStatusCode.Created, response);
        var brokerId = (await Read<JsonObject>(response))["id"]!.GetValue<Guid>();

        Tracker.Add($"broker {brokerId}", () => BrokerClients.DeleteBroker(creator, brokerId));
        return brokerId;
    }

    /// <summary>
    /// Starts the MQTT client of the broker in the worker and waits until it is connected.
    /// </summary>
    protected async Task StartClient(Guid brokerId, HttpClient? client = null)
    {
        var owner = client ?? Owner;

        using var response = await owner.PostAsync(Paths.ClientsPath(brokerId), Json(new JsonObject
        {
            ["username"] = Settings.Mqtt.Username,
            ["password"] = Settings.Mqtt.Password,
        }));

        await AssertStatus(HttpStatusCode.NoContent, response);
        await BrokerClients.WaitForStatus(owner, brokerId, BrokerClients.Connected);
    }

    /// <summary>
    /// Stops the MQTT client of the broker and waits until the worker no longer has it.
    /// </summary>
    protected async Task StopClient(Guid brokerId, HttpClient? client = null)
    {
        var owner = client ?? Owner;

        using var response = await owner.DeleteAsync(Paths.ClientsPath(brokerId));

        await AssertStatus(HttpStatusCode.NoContent, response);
        await BrokerClients.WaitForStatus(owner, brokerId, BrokerClients.NoClient);
    }

    /// <summary>
    /// The id of the latest session of the client of the broker, as <c>GET .../clients</c> reports it.
    /// </summary>
    protected async Task<Guid> ReadLatestSessionId(Guid brokerId)
    {
        using var response = await Owner.GetAsync(Paths.ClientsPath(brokerId));
        await AssertStatus(HttpStatusCode.OK, response);

        var sessionId = (await Read<JsonObject>(response))["latestSessionId"]?.GetValue<Guid?>();
        Assert.True(sessionId is not null && sessionId != Guid.Empty, $"The client of broker {brokerId} reports no latest session.");
        return sessionId.Value;
    }

    /// <summary>
    /// The logs of a session of the broker: the event type and the data of each.
    /// </summary>
    protected async Task<IReadOnlyList<(string? EventType, string? Data)>> ReadSessionLogs(Guid brokerId, Guid sessionId)
    {
        using var response = await Owner.GetAsync($"{Paths.SessionsPath(brokerId)}/{sessionId}");
        await AssertStatus(HttpStatusCode.OK, response);

        return (await Read<JsonObject>(response))["logs"]!.AsArray()
            .OfType<JsonObject>()
            .Select(log => (log["eventType"]?.GetValue<string>(), log["data"]?.GetValue<string>()))
            .ToList();
    }

    /// <summary>
    /// Makes the broker the data source of the home and registers in <see cref="Tracker"/> the
    /// removal of the data source, because the API refuses to delete a broker that a home uses. The
    /// removal is sent only when the home still has a data source.
    /// </summary>
    protected async Task AttachBroker(Guid homeId, Guid brokerId)
    {
        var path = $"{Paths.HomesPath}/{homeId}/datasource";

        using var response = await Owner.PutAsync(path, Json(new JsonObject { ["brokerId"] = brokerId }));

        await AssertStatus(HttpStatusCode.NoContent, response);
        Tracker.Add($"data source of home {homeId}", () => RemoveDataSourceIfSet(homeId));
    }

    // The API answers 500 to the removal of a data source that the home no longer has, for example
    // after a test removed it itself, so the tracker first reads the home.
    private async Task RemoveDataSourceIfSet(Guid homeId)
    {
        var home = $"{Paths.HomesPath}/{homeId}";

        using (var read = await Owner.GetAsync(home))
        {
            // 400: the home is gone, and its data source with it.
            if (read.StatusCode == HttpStatusCode.BadRequest)
                return;

            if (read.StatusCode != HttpStatusCode.OK)
            {
                var body = await read.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"GET {home} answered {(int)read.StatusCode}: {body}");
            }

            if ((await Read<JsonObject>(read))["dataSource"] is null)
                return;
        }

        await DeleteIfPresent(Owner, $"{home}/datasource", DataSourceGone);
    }

    // What the API answers to the delete of a resource that is gone. A test may delete what it
    // created itself, so the tracker accepts this answer besides 204. Any other answer is a cleanup
    // failure.
    // A home: 400, because the account no longer owns it.
    private static readonly HttpStatusCode[] HomeGone = [HttpStatusCode.BadRequest];
    // A room: 404 in a home that exists, and 400 when the home is gone too.
    private static readonly HttpStatusCode[] RoomGone = [HttpStatusCode.NotFound, HttpStatusCode.BadRequest];
    // A data source: the tracker removes it only after it read that the home still has one.
    private static readonly HttpStatusCode[] DataSourceGone = [];
    // A device, an operation or a dashboard: 404.
    private static readonly HttpStatusCode[] DeviceGone = [HttpStatusCode.NotFound];
    private static readonly HttpStatusCode[] OperationGone = [HttpStatusCode.NotFound];
    private static readonly HttpStatusCode[] DashboardGone = [HttpStatusCode.NotFound];
    // A widget: 400, because the API checks the access first and a widget that is gone gives none.
    private static readonly HttpStatusCode[] WidgetGone = [HttpStatusCode.BadRequest];

    private static async Task DeleteIfPresent(HttpClient client, string path, HttpStatusCode[] gone)
    {
        using var response = await client.DeleteAsync(path);
        if (response.StatusCode == HttpStatusCode.NoContent || gone.Contains(response.StatusCode))
            return;

        var body = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException($"DELETE {path} answered {(int)response.StatusCode}: {body}");
    }

    /// <summary>
    /// The owner reads <paramref name="path"/>; the answer must be 200 with a JSON object.
    /// </summary>
    protected async Task<JsonObject> ReadJson(string path)
    {
        using var response = await Owner.GetAsync(path);
        await AssertStatus(HttpStatusCode.OK, response);

        return await Read<JsonObject>(response);
    }

    /// <summary>
    /// The objects in <c>items</c> of what the owner reads at <paramref name="path"/>.
    /// </summary>
    protected async Task<List<JsonObject>> ReadItems(string path) =>
        (await ReadJson(path))["items"]!.AsArray().OfType<JsonObject>().ToList();

    protected static HttpContent Json(JsonNode body) =>
        new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");

    protected static async Task<T> Read<T>(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(body, JsonSerializerOptions.Web)
            ?? throw new InvalidOperationException($"The answer is not a {typeof(T).Name}: {body}");
    }

    protected static async Task AssertStatus(HttpStatusCode expected, HttpResponseMessage response)
    {
        if (response.StatusCode == expected)
            return;

        var body = await response.Content.ReadAsStringAsync();
        Assert.Fail($"Expected {expected} but got {(int)response.StatusCode}: {body}");
    }
}
