namespace Senswave.Devices.EndTests.DashboardsTests.GetDashboards;

[Collection("Sequential")]
public class GetDashboardsTests(TestApiFactory factory) : BaseDeviceTest(factory)
{
    private const string devicesBasePath = "api/devices/dashboards";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var hasDevice = await EnsureUserHasDevice();

        // Act
        var response = await client.GetAsync($"{devicesBasePath}?deviceId={hasDevice}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDashboards()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var hasDevice = await EnsureUserHasDevice();

        // Act
        var response = await client.GetAsync($"{devicesBasePath}?deviceId={hasDevice}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);

        var items = JsonSerializer.Deserialize<IList<DashboardDto>>(responseContent) ?? [];
        Assert.True(items.Count > 0);
    }

    [Fact]
    public async Task CannotGetEmptyDeviceDashboard()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        // Act
        var response = await client.GetAsync($"{devicesBasePath}?deviceId=");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
