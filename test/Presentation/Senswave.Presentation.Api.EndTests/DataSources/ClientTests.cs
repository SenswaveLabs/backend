namespace Senswave.Presentation.Api.EndTests.DataSources;

[Trait("Collection", "EnvironmentTests")]
public class ClientTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    private static readonly TimeSpan LogTimeout = TimeSpan.FromSeconds(30);

    // The start opens a session and the stop finishes it, so the same broker also shows the sessions.
    [Fact]
    public async Task Client_StartStateRestartStopAndSessions()
    {
        // Arrange
        var brokerId = await CreateBroker();
        Assert.Equal(BrokerClients.NoClient, await ReadStatus(brokerId));

        // Act: list the sessions of a broker that never had a client
        using var noSessions = await Owner.GetAsync(Paths.SessionsPathV2(brokerId));

        // Assert
        Assert.Empty((await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, noSessions))["items"]!.AsArray());

        // Act: start (the helper asserts 204 and waits until the client is connected)
        await StartClient(brokerId);

        // Assert
        Assert.Equal(BrokerClients.Connected, await ReadStatus(brokerId));
        var sessionId = await ReadLatestSessionId(brokerId);

        // Act: restart. The worker restarts only a client that lost its connection, so it refuses a
        // connected client with 400 and the client stays connected.
        using var restart = await Owner.PatchAsync($"{Paths.ClientsPath(brokerId)}/restart", null);

        // Assert
        await Assert.Status(HttpStatusCode.BadRequest, restart);
        await BrokerClients.WaitForStatus(Owner, brokerId, BrokerClients.Connected);

        // Act: stop (the helper asserts 204 and waits until the worker has no client)
        await StopClient(brokerId);

        // Assert: a stopped client cannot be stopped again
        Assert.Equal(BrokerClients.NoClient, await ReadStatus(brokerId));
        using var stopAgain = await Owner.DeleteAsync(Paths.ClientsPath(brokerId));
        await Assert.Status(HttpStatusCode.BadRequest, stopAgain);

        // Act: list the sessions
        using var sessions = await Owner.GetAsync(Paths.SessionsPath(brokerId));

        // Assert: the list holds the session, marked finished
        var session = (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, sessions))["items"]!.AsArray()
            .OfType<JsonObject>()
            .FirstOrDefault(item => item["id"]?.GetValue<Guid>() == sessionId);
        Assert.True(session is not null, $"The sessions of broker {brokerId} do not list session {sessionId}.");
        Assert.True(session["finished"]?.GetValue<bool>(), $"Session {sessionId} of a stopped client is not finished.");

        // Act: list the sessions in version 2
        using var sessionsV2 = await Owner.GetAsync(Paths.SessionsPathV2(brokerId));

        // Assert
        var sessionIds = (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, sessionsV2))["items"]!.AsArray()
            .Select(item => item!["id"]!.GetValue<Guid>());
        Assert.Contains(sessionId, sessionIds);

        // Act and Assert: the worker writes the logs through the message bus, so the Connected log
        // may come a moment after the client connected. The poll fails when it never comes.
        await Poll.Until(
            async () => (await ReadSessionLogs(brokerId, sessionId)).Any(log => log.EventType == "Connected"),
            LogTimeout,
            $"session {sessionId} to log Connected");
    }

    [Fact]
    public async Task Client_RestartAfterLostConnection()
    {
        // Arrange: the worker connects with the client name of the broker as its MQTT client id
        var brokerId = await CreateBroker();
        await StartClient(brokerId);

        using var readBroker = await Owner.GetAsync($"{Paths.BrokersPath}/{brokerId}");
        var answer = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, readBroker);
        var clientId = answer["clientName"]!.GetValue<string>();

        // The test must never take over a session that is not its own on a shared broker.
        Assert.StartsWith(Settings.RunPrefix, clientId, StringComparison.Ordinal);

        // A device with the same id takes the session over. The broker disconnects the worker's
        // client, and the worker does not reconnect after a takeover.
        await using (await MqttDevice.Connect(Settings.Mqtt, clientId))
        {
            await BrokerClients.WaitForStatus(Owner, brokerId, BrokerClients.ConnectionLost);
        }

        // Act: the Stopped state lasts only for the cleanup span of the worker (120 seconds by
        // default). A restart that answers 400 after a long wait means that window was missed.
        using var restart = await Owner.PatchAsync($"{Paths.ClientsPath(brokerId)}/restart", null);

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, restart);
        await BrokerClients.WaitForStatus(Owner, brokerId, BrokerClients.Connected);
    }

    [Fact]
    public async Task Client_ReceivesAMessageFromTheBroker()
    {
        // Arrange: a subscription that exists before the start, so the worker subscribes on connect
        var brokerId = await CreateBroker();
        var topic = NewTopic("client");
        using var subscribe = await Owner.PostAsync(
            Paths.SubscribtionsPath(brokerId),
            Json(new JsonObject { ["topic"] = topic }));
        await Assert.Status(HttpStatusCode.Created, subscribe);

        await StartClient(brokerId);
        var sessionId = await ReadLatestSessionId(brokerId);

        // The worker logs Connected after it has subscribed to the topics of the broker.
        await Poll.Until(
            async () => (await ReadSessionLogs(brokerId, sessionId)).Any(log => log.EventType == "Connected"),
            LogTimeout,
            $"session {sessionId} to log Connected");

        await using var device = await MqttDevice.Connect(Settings.Mqtt);

        // Act: a device publishes on the topic through the real broker
        await device.Publish(topic, "{\"state\":\"on\"}");

        // Assert: the worker received it and logged it in the session
        await Poll.Until(
            async () => (await ReadSessionLogs(brokerId, sessionId))
                .Any(log => log.EventType == "MessageReceived" && LogTopic(log.Data) == topic),
            LogTimeout,
            $"session {sessionId} to log a message received on '{topic}'");
    }

    private async Task<string?> ReadStatus(Guid brokerId)
    {
        using var response = await Owner.GetAsync(Paths.ClientsPath(brokerId));
        var broker = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response);
        return broker["connectionStatus"]?.GetValue<string>();
    }

    // The data of a received message is a JSON object with the topic.
    private static string? LogTopic(string? data) =>
        data is null ? null : JsonNode.Parse(data)?["Topic"]?.GetValue<string>();
}
