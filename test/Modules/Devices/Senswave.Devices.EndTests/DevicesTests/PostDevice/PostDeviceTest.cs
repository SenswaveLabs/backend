using MassTransit;
using MassTransit.Clients;
using Senswave.Integration.Homes.HomeOwner;
using Senswave.TestInfrastructure.Extensions;

namespace Senswave.Devices.EndTests.DevicesTests.PostDevice;

[Collection("Sequential")]
public class PostDeviceTest(TestApiFactory factory) : BaseDeviceTest(factory)
{
    private const string _baseDevicePath = "api/devices";
    // private IRequestClient<HomeOwnerRequest> homeOwnerClient = new RequestClient<HomeOwnerRequest>();
    
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = Factory.CreateClient();
        var ensureUserHasHome = await EnsureUserHasHome();
        var request = CreateExampleRequest(ensureUserHasHome, "Freezer300");
        
        // Act
        var response = await client.PostAsync(_baseDevicePath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanNotCreateDeviceToNotHisHome()
    {
        // Arrange
        var malicious = Factory.CreateClient();

        var adminHome = await EnsureUserHasHome();
        await AuthorizeClientAsUser(malicious);

        var request = CreateExampleRequest(adminHome, "Freezer300");
        
        // Act
        var response = await malicious.PostAsync(_baseDevicePath, request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanAddDevice()
    {
        // Arrange
        var admin = Factory.CreateClient();

        var adminHome = await EnsureUserHasHome();
        await AuthorizeClientAsAdmin(admin);

        var uniquePostfix = Guid.NewGuid().ToString().Substring(0, 10);
        
        var request = CreateExampleRequest(adminHome, "Freezer" + uniquePostfix);
        
        // Act
        var response = await admin.PostAsync(_baseDevicePath, request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanNotAddDeviceWithTheSameName()
    {
        var admin = Factory.CreateClient();

        var adminHome = await EnsureUserHasHome();
        await AuthorizeClientAsAdmin(admin);

        var uniquePostfix = Guid.NewGuid().ToString().Substring(0, 10);
        
        var request = CreateExampleRequest(adminHome, "Freezer" + uniquePostfix);
        
        // Act
        var successAdd = await admin.PostAsync(_baseDevicePath, request.Serialize());
        var refuseToAdd = await admin.PostAsync(_baseDevicePath, request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, successAdd.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, refuseToAdd.StatusCode);
    }

    private PostDeviceTestDto CreateExampleRequest(Guid homeId, string name)
    {
        return new PostDeviceTestDto
        {
            HomeId = homeId,
            Icon = "default-icon",
            Name = name
        };
    }
    
}