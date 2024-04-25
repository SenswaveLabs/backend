using Senswave.Devices.EndTests.DevicesTests.Shared;

namespace Senswave.Devices.EndTests.DevicesTests.GetDevices;

[Collection("Sequential")]
public class GetDevicesTests(TestApiFactory factory) : BaseDeviceTest(factory)
{
    private const string devicesBasePath = "api/devices";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var ensureUserHasHome = await EnsureUserHasHome();

        // Act
        var response = await client.GetAsync($"{devicesBasePath}?homeId={ensureUserHasHome}");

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
        var response = await client.GetAsync($"{devicesBasePath}?homeId={ensureUserHasHome}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);

        var items = JsonSerializer.Deserialize<IList<DeviceDto>>(responseContent) ?? [];
        Assert.True(items.Count > 0);
    }

    [Fact]
    public async Task FailsToGetSecondPage()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var ensureUserHasHome = await EnsureUserHasHome();

        // Act
        var response = await client.GetAsync($"{devicesBasePath}?homeId={ensureUserHasHome}&size=300&page=2");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
