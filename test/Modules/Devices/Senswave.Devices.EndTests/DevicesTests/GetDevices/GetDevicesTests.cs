using Senswave.Devices.EndTests.DevicesTests.Shared;
using Senswave.TestInfrastructure.BaseTest;

namespace Senswave.Devices.EndTests.DevicesTests.GetDevices;

[Collection("Sequential")]
public class GetDevicesTests(TestApiFactory factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var homeId = await PostHome();
        await PostDevice(homeId);
        var response = await client.GetAsync($"{_baseDevicesPath}?homeId={homeId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDevices()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var homeId = await PostHome();
        await PostDevice(homeId);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseDevicesPath}?homeId={homeId}");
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

        // Act
        var homeId = await PostHome();
        await PostDevice(homeId);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseDevicesPath}?homeId={homeId}&size=3000&page=2");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
