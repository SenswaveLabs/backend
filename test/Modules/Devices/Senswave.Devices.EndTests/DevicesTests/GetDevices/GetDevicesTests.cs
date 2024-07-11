using Senswave.Devices.EndTests.DevicesTests.Shared;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;

namespace Senswave.Devices.EndTests.DevicesTests.GetDevices;

[Collection("Base E2E Tests Collection")]
public class GetDevicesTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PostDevice(home);
        var response = await client.GetAsync($"{_baseDevicesPath}?homeId={home}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDevices()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PostDevice(home);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseDevicesPath}?homeId={home}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(responseContent);
        var items = JsonSerializer.Deserialize<DeviceListDto>(responseContent) ?? new();
        Assert.True(items.Items.Count() > 0);
    }

    [Fact]
    public async Task FailsToGetSecondPage()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PostDevice(home);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseDevicesPath}?homeId={home}&size=3000&page=2");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
