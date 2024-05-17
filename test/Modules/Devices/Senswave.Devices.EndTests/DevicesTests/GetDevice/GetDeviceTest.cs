using Senswave.TestInfrastructure.BaseTest;

namespace Senswave.Devices.EndTests.DevicesTests.GetDevice;

[Collection("Sequential")]
public class GetDeviceTest(TestApiFactory factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        
        // Act
        var homeId = await PostHome();
        var deviceId = await PostDevice(homeId);
        var response = await client.GetAsync($"{_baseDevicesPath}/{deviceId}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisDevice()
    {
        // Arrange
        var admin = Factory.CreateClient();

        // Act
        var homeId = await PostHome();
        var deviceId = await PostDevice(homeId);
        await AuthorizeClientAsUser(admin);
        var response = await admin.GetAsync($"{_baseDevicesPath}/{deviceId}");
        
        // Assert
        var data = await response.Content.ReadAsStringAsync();
        
        Assert.NotNull(data);
        
        GetDeviceResponse deviceResponse = JsonSerializer.Deserialize<GetDeviceResponse>(data)!;
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(deviceId, deviceResponse.Id);
    }

    [Fact]
    public async Task UserCanNotGetNotHisDevice()
    {
        // Arrange
        var admin = Factory.CreateClient();

        // Act
        var homeId = await PostHome();
        var deviceId = await PostDevice(homeId);
        await AuthorizeClientAsAdmin(admin);
        var response = await admin.GetAsync($"{_baseDevicesPath}/{deviceId}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}