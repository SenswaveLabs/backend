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
    protected ResourceTracker Tracker { get; } = new();

    public virtual Task InitializeAsync() => Task.CompletedTask;

    public virtual async Task DisposeAsync()
    {
        foreach (var failure in await Tracker.DeleteAll())
            output.WriteLine(failure);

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
