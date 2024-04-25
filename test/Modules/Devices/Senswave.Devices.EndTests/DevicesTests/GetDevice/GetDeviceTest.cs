namespace Senswave.Devices.EndTests.DevicesTests.GetDevice;

[Collection("Sequential")]
public class GetDeviceTest(TestApiFactory factory): BaseDeviceTest(factory)
{
    private const string devicesBasePath = "api/devices";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var deviceId = await EnsureUserHasDevice();
        
        // Act
        var path = $"{devicesBasePath}/{deviceId}";
        var response = await client.GetAsync(path);
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisDevice()
    {
        // Arrange
        var admin = Factory.CreateClient();
        await AuthorizeClientAsAdmin(admin);
        var deviceId = await EnsureUserHasDevice();
        
        // Act
        var path = $"{devicesBasePath}/{deviceId}";
        var response = await admin.GetAsync(path);
        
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
        var stealer = Factory.CreateClient();
        await AuthorizeClientAsAdmin(admin);
        await AuthorizeClientAsUser(stealer);
        
        var deviceId = await EnsureUserHasDevice(forAdmin: true);
        
        // Act
        var path = $"{devicesBasePath}/{deviceId}";
        var response = await stealer.GetAsync(path);
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}