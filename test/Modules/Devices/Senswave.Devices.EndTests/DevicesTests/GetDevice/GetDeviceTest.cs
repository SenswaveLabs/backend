using Senswave.Homes.Domain.Homes.Entities;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.DevicesTests.GetDevice;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetDeviceTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        
        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var response = await client.GetAsync($"{_baseDevicesPath}/{deviceId}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisDevice()
    {
        // Arrange
        var admin = CreateClient();
        
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var room = await PostRoom(home);
        var deviceId = await PostDevice(home, room);
        
        await AuthorizeClientAsUser(admin);
        
        // Act
        var response = await admin.GetAsync($"{_baseDevicesPath}/{deviceId}");
        
        // Assert
        var data = await response.Content.ReadAsStringAsync();
        
        Assert.NotNull(data);
        
        GetDeviceResponse deviceResponse = JsonSerializer.Deserialize<GetDeviceResponse>(data)!;
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(deviceId, deviceResponse.Id);
        Assert.Equal(room, deviceResponse.RoomId);
    }

    [Fact]
    public async Task UserCanNotGetNotHisDevice()
    {
        // Arrange
        var admin = CreateClient();

        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        await AuthorizeClientAsAdmin(admin);
        var response = await admin.GetAsync($"{_baseDevicesPath}/{deviceId}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}