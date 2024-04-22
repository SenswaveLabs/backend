namespace Senswave.Devices.EndTests.DashboardsTests.GetDashboard;

[Collection("Sequential")]
public class GetDashboardTests(TestApiFactory factory) : BaseDeviceTest(factory)
{
    private const string devicesBasePath = "api/devices/dashboards";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var dashboard = await EnsureUserHasDashboard();

        // Act
        var response = await client.GetAsync($"{devicesBasePath}/{dashboard}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDashboard()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var dashboard = await EnsureUserHasDashboard();

        // Act
        var response = await client.GetAsync($"{devicesBasePath}/{dashboard}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);

        var items = JsonSerializer.Deserialize<DashboardDto>(responseContent);
        Assert.True(items!.Widgets.Count > 0);
        Assert.All(items.Widgets, widget => Assert.NotNull(widget.Id));
        Assert.All(items.Widgets, widget => Assert.NotNull(widget.Operation));
    }
}
