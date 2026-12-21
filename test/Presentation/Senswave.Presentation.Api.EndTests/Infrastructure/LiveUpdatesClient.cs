using Microsoft.AspNetCore.SignalR.Client;

namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// A client of the live updates hub, signed in as one account. It keeps every update that arrives,
/// so an update that arrives before <see cref="WaitFor"/> is called is not lost.
/// </summary>
/// <remarks>
/// The hub sends updates only to the connections that called <c>Initialize</c> for a home. It
/// allows each connection a few <c>Initialize</c> calls in a time window (the
/// <c>LiveUpdates:RateLimiter</c> settings); the other calls are not limited.
/// </remarks>
public sealed class LiveUpdatesClient : IAsyncDisposable
{
    private static readonly TimeSpan InitializeTimeout = TimeSpan.FromSeconds(30);

    private readonly HubConnection _connection;
    private readonly List<(string Type, JsonNode Data)> _updates = [];
    private readonly Lock _lock = new();
    private TaskCompletionSource<string?> _initialized = NewInitialization();

    private LiveUpdatesClient(HubConnection connection)
    {
        _connection = connection;

        // An update without data matches nothing, so it is not kept.
        _connection.On<string, JsonNode?>("Update", (type, data) =>
        {
            if (data is null)
                return;

            lock (_lock)
                _updates.Add((type, data));
        });
        _connection.On("Initialized", () => _initialized.TrySetResult(null));
        _connection.On<string>("FailedToInitialize", reason => _initialized.TrySetResult(reason));
    }

    /// <summary>
    /// Connects to the hub with the access token of <paramref name="session"/>. The connection gets
    /// no updates until <see cref="Initialize"/> is called.
    /// </summary>
    public static async Task<LiveUpdatesClient> Connect(EnvironmentSettings settings, ApiSession session)
    {
        // The hub reads the token from the access_token query parameter, which the client sets.
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(settings.ApiUrl, Paths.LiveUpdatePath), options =>
                options.AccessTokenProvider = () => Task.FromResult<string?>(session.AccessToken))
            .Build();

        var client = new LiveUpdatesClient(connection);
        try
        {
            await connection.StartAsync();
            return client;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    /// <summary>
    /// Subscribes the connection to the updates of the home, its data source and the devices that
    /// the home has now. A device created later is not included. Throws when the hub refuses.
    /// Call it once at a time: a second call before the first returns replaces what the first waits for.
    /// </summary>
    public async Task Initialize(Guid homeId)
    {
        _initialized = NewInitialization();

        await _connection.InvokeAsync("Initialize", homeId.ToString());

        string? failure;
        try
        {
            failure = await _initialized.Task.WaitAsync(InitializeTimeout);
        }
        catch (TimeoutException)
        {
            throw new TimeoutException(
                $"Timed out after {InitializeTimeout.TotalSeconds:0} s waiting for the hub to initialize home {homeId}.");
        }

        if (failure is not null)
            throw new InvalidOperationException($"The hub did not initialize home {homeId}: {failure}");
    }

    /// <summary>
    /// The data of the first update of <paramref name="updateType"/> that matches, received since
    /// the connection started.
    /// </summary>
    public async Task<JsonNode> WaitFor(string updateType, Func<JsonNode, bool> match, TimeSpan timeout)
    {
        try
        {
            return await Poll.Until(
                () => Task.FromResult(Find(updateType, match)),
                timeout,
                $"a live update '{updateType}' that matches");
        }
        catch (TimeoutException exception)
        {
            string received;
            lock (_lock)
                received = string.Join(", ", _updates.Select(update => $"{update.Type} {update.Data.ToJsonString()}"));

            throw new TimeoutException($"{exception.Message} Received: [{received}]", exception);
        }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            await _connection.StopAsync();
        }
        finally
        {
            await _connection.DisposeAsync();
        }
    }

    private JsonNode? Find(string updateType, Func<JsonNode, bool> match)
    {
        lock (_lock)
        {
            return _updates
                .Where(update => update.Type == updateType && match(update.Data))
                .Select(update => update.Data)
                .FirstOrDefault();
        }
    }

    private static TaskCompletionSource<string?> NewInitialization() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);
}
