using Senswave.DataSources.EndTests;

namespace Senswave.Devices.EndTests.DevicesTests;

[Collection("Sequential")]
public class GetDevicesTests(TestApiFactory factory) : BaseDeviceTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var ensureUserHasHome = await EnsureUserHasHome();

        // Act
        var response = await client.GetAsync($"{_homesBasePath}?homeId={ensureUserHasHome}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDevices()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var ensureUserHasHome = await EnsureUserHasHome();

        // Act
        var response = await client.GetAsync($"{_homesBasePath}?homeId={ensureUserHasHome}");
        var responseContent = await response.Content.ReadAsStringAsync();
        var brokerConnections = JsonSerializer.Deserialize<IList<object>>(responseContent) ?? [];

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
        Assert.True(brokerConnections.Count > 0);
    }

    [Fact]
    public async Task FailsToGetSecondPage()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var ensureUserHasHome = await EnsureUserHasHome();

        // Act
        var response = await client.GetAsync($"{_homesBasePath}?homeId={ensureUserHasHome}&size=300&page=2");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
