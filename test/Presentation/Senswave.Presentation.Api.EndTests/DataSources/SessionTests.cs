namespace Senswave.Presentation.Api.EndTests.DataSources;

[Trait("Collection", "EnvironmentTests")]
public class SessionTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Sessions_AreListedAndReadable()
    {
        // Arrange: each start of the client opens a session, the stop finishes it
        var brokerId = await CreateBroker();
        await StartClient(brokerId);
        var sessionId = await ReadLatestSessionId(brokerId);
        await StopClient(brokerId);

        // Act
        using var list = await Owner.GetAsync(Paths.SessionsPath(brokerId));

        // Assert: the list holds the session, marked finished
        await AssertStatus(HttpStatusCode.OK, list);
        var session = (await Read<JsonObject>(list))["items"]!.AsArray()
            .OfType<JsonObject>()
            .FirstOrDefault(item => item["id"]?.GetValue<Guid>() == sessionId);
        Assert.True(session is not null, $"The sessions of broker {brokerId} do not list session {sessionId}.");
        Assert.True(session["finished"]?.GetValue<bool>(), $"Session {sessionId} of a stopped client is not finished.");

        // Act and Assert: the worker writes the logs through the message bus, so the Connected log
        // may come a moment after the client connected. The poll fails when it never comes.
        await Poll.Until(
            async () => (await ReadSessionLogs(brokerId, sessionId)).Any(log => log.EventType == "Connected"),
            TimeSpan.FromSeconds(30),
            $"session {sessionId} to log Connected");
    }
}
