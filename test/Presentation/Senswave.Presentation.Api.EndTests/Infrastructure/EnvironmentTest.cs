using System.Text;

namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Base class of the tests that call a running environment. It gives each test the signed-in
/// clients of the fixture, a new anonymous client and a tracker that deletes what the test created.
/// </summary>
[Collection(EnvironmentCollection.Name)]
public abstract class EnvironmentTest(EnvironmentFixture fixture, ITestOutputHelper output) : IAsyncLifetime
{
    private const int MaxNameLength = 29;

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

        Tracker.Add($"home {homeId}", () => DeleteIfPresent(creator, $"{Paths.HomesPath}/{homeId}"));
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

        Tracker.Add($"room {roomId}", () => DeleteIfPresent(creator, Paths.RoomPath(homeId, roomId)));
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

    // A test may delete what it created itself. For a home that is gone the API answers 400, because
    // the account no longer owns it; for a room that is gone it answers 404.
    private static async Task DeleteIfPresent(HttpClient client, string path)
    {
        using var response = await client.DeleteAsync(path);
        if (response.StatusCode is HttpStatusCode.NoContent or HttpStatusCode.NotFound or HttpStatusCode.BadRequest)
            return;

        var body = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException($"DELETE {path} answered {(int)response.StatusCode}: {body}");
    }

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
