using Senswave.Devices.EndTests.Models;
using Senswave.TestInfrastructure.BaseTest;
using Senswave.TestInfrastructure.Extensions;

namespace Senswave.Devices.EndTests.DevicesTests.PatchDevice;

[Collection("Sequential")]
public class PatchDeviceTest(TestApiFactory factory) : BaseFeatureTest(factory)
{

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var admin = factory.CreateClient();
        var home = await PostHome();
        var room = await PostRoom(home);
        var device = await PostDevice(home);
        
        var request = ToRequest(home, room);
        
        // Act
        var response = await admin.PatchAsync($"{_baseDevicesPath}/{device}", request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorking()
    {
        var user = factory.CreateClient();
        await AuthorizeClientAsUser(user);
        
        var home = await PostHome();
        var room = await PostRoom(home);
        var device = await PostDevice(home);
        
        var tooLongNameRequest = ToRequest(home, room);
        tooLongNameRequest.Name = Guid.NewGuid().ToString() + Guid.NewGuid().ToString();

        var tooLongIcon = ToRequest(home, room);
        tooLongIcon.Icon = Guid.NewGuid().ToString() + Guid.NewGuid().ToString();
        
        // Act
        var response1 = await user.PatchAsync($"{_baseDevicesPath}/{device}", tooLongNameRequest.Serialize());
        var response2 = await user.PatchAsync($"{_baseDevicesPath}/{device}", tooLongIcon.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
    }

    [Fact]
    public async Task DeviceShouldBelongToUser()
    {
        // Arrange
        var admin = factory.CreateClient();
        await AuthorizeClientAsAdmin(admin);
        
        var userHome = await PostHome();
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);
        
        var request = ToRequest(userHome, userRoom);
        
        // Act
        var response = await admin.PatchAsync($"{_baseDevicesPath}/{userDevice}", request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPatchDevice()
    {
        var user = factory.CreateClient();
        await AuthorizeClientAsUser(user);
        
        var userHome = await PostHome();
        var userRoom = await PostRoom(userHome);
        var userDevice = await PostDevice(userHome);
        
        var request = ToRequest(userHome, userRoom);
        
        // Act
        var response = await user.PatchAsync($"{_baseDevicesPath}/{userDevice}", request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task RoomShouldBeInHome()
    {
        var user = factory.CreateClient();
        await AuthorizeClientAsUser(user);
        
        var userHome = await PostHome();
        var anotherUserHome = await PostHome();
        
        var userRoom = await PostRoom(anotherUserHome);
        var userDevice = await PostDevice(userHome);
        
        var request = ToRequest(userHome, userRoom);
        
        // Act
        var response = await user.PatchAsync($"{_baseDevicesPath}/{userDevice}", request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    private PatchDeviceTestDto ToRequest(Guid homeId, Guid roomId)
        => new PatchDeviceTestDto
        {
            HomeId = homeId,
            RoomId = roomId,
            Name = "Device" + Guid.NewGuid().ToString().Substring(1, 20),
            Icon = "Icon" + Guid.NewGuid().ToString().Substring(1, 10)
        };

}