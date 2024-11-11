using System.Runtime.Serialization;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.DashboardsTests.PostDashboard;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PostDashboardTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var admin = CreateClient();
        var request = new PostDashboardRequest().Serialize();
        
        // Act
        var response = await admin.PostAsync(_baseDashboardsPath, request);
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotCreateDashboardToNotHisDevice()
    {
        // Arrange
        var malicious = CreateClient();
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId, Guid.NewGuid().ToString().Substring(1, 20), 4).Serialize();

        // Act
        await AuthorizeClientAsAdmin(malicious);
        var response = await malicious.PostAsync(_baseDashboardsPath, request);
        
        // Arrange
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanCreateDashboard()
    {   
        // Arrange
        var client = CreateClient();
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId, Guid.NewGuid().ToString().Substring(1, 20), 4)
            .Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseDashboardsPath, request);
        
        // Arrange
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task ValdidationWorking()
    {
        // Arrange
        var admin = CreateClient();

        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);

        string name = $"{Guid.Empty}{Guid.NewGuid()}{Guid.NewGuid()}";
        var tooLongName = CreateRequest(deviceId, name + "123", 4).Serialize();
        var columnOutOfRange = CreateRequest(deviceId, name, 7).Serialize();
        var correctRequest = CreateRequest(deviceId, "CORRNAME", 5).Serialize();
        var dashboardAlreadyCreated = CreateRequest(deviceId, "CORRNAME", 1).Serialize();

        // Act
        await AuthorizeClientAsUser(admin);
        var wrongResponse1 = await admin.PostAsync(_baseDashboardsPath, tooLongName);
        var wrongResponse2 = await admin.PostAsync(_baseDashboardsPath, columnOutOfRange);
        var createdResponse = await admin.PostAsync(_baseDashboardsPath, correctRequest);
        var wrongResponse3 = await admin.PostAsync(_baseDashboardsPath, dashboardAlreadyCreated);
        
        // Arrange
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse2.StatusCode);
        Assert.Equal(HttpStatusCode.Created, createdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, wrongResponse3.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanPostDashboard(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId, Guid.NewGuid().ToString().Substring(1, 20), 4)
            .Serialize();
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { deviceId }, new List<string> { privilege }));
        
        // Act
        var response = await friend.PostAsync(_baseDashboardsPath, request);
        
        // Arrange
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [InlineData(_getPrivilege)]
    [InlineData(_invokePrivilege)]
    public async Task UserWithNonProperPrivilegeCanNotPostDashboard(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId, Guid.NewGuid().ToString().Substring(1, 20), 4)
            .Serialize();
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { deviceId }, new List<string> { privilege }));
        
        // Act
        var response = await friend.PostAsync(_baseDashboardsPath, request);
        
        // Arrange
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    private static PostDashboardRequest CreateRequest(Guid deviceId, string name, int columns) 
        => new()
        {
            DeviceId = deviceId,
            Name = name,
            Columns = columns,
            Icon = "print-outline"
        };
}