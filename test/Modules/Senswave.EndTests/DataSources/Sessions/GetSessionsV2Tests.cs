using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.DataSources;

namespace Senswave.EndTests.DataSources.Sessions;

[Trait("Collection", "EndTest")]
public class GetSessionsV2Tests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();

        // Act
        var response = await client.GetAsync(Paths.SessionsPathV2(broker));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanFetchSessions()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var session = await PrepareSessionWithLogs(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(Paths.SessionsPathV2(broker));
        var sessions = await ReadSessions(response);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = Assert.Single(sessions.Items);
        Assert.Equal(session, item.Id);
    }

    [Fact]
    public async Task BrokerWithoutSessionsReturnsEmptyList()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(Paths.SessionsPathV2(broker));
        var sessions = await ReadSessions(response);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(sessions.Items);
    }

    [Fact]
    public async Task PageOutOfBoundsReturnsEmptyList()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        await PrepareSessionWithLogs(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.SessionsPathV2(broker)}?page=2");
        var sessions = await ReadSessions(response);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(sessions.Items);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("size=0")]
    public async Task InvalidPagingIsRejected(string paging)
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.SessionsPathV2(broker)}?{paging}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task NotOwnerGetsNotFound()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        await PrepareSessionWithLogs(broker);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync(Paths.SessionsPathV2(broker));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("BrokerNotFound", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task MissingBrokerReturnsNotFound()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(Paths.SessionsPathV2(Guid.NewGuid()));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("BrokerNotFound", await response.Content.ReadAsStringAsync());
    }

    private static async Task<SessionsDto> ReadSessions(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<SessionsDto>(content) ?? new();
    }
}
