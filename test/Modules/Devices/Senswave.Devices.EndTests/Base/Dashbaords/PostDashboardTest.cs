using Docker.DotNet.Models;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Dashbaords;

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
        var response = await admin.PostAsync(Paths.DashboardsPath, request);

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
        var response = await malicious.PostAsync(Paths.DashboardsPath, request);

        // Arrange
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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
        var response = await client.PostAsync(Paths.DashboardsPath, request);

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
        var wrongResponse1 = await admin.PostAsync(Paths.DashboardsPath, tooLongName);
        var wrongResponse2 = await admin.PostAsync(Paths.DashboardsPath, columnOutOfRange);
        var createdResponse = await admin.PostAsync(Paths.DashboardsPath, correctRequest);
        var wrongResponse3 = await admin.PostAsync(Paths.DashboardsPath, dashboardAlreadyCreated);

        // Arrange
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse2.StatusCode);
        Assert.Equal(HttpStatusCode.Created, createdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, wrongResponse3.StatusCode);
    }

    [Fact]
    public async Task UserWithProperPrivilegeCanPostDashboard()
    {
        // Arrange
        var friend = CreateClient();
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId, Guid.NewGuid().ToString().Substring(1, 20), 4);
        await PrepareHomeSharingForAdmin(homeId);
        await PrepareDeviceSharing(_managePrivilege, deviceId);

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.PostAsync(Paths.DashboardsPath, request.Serialize());

        // Arrange
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(NotManageDevicePrivileges))]
    public async Task UserWithNonProperPrivilegeCanNotPostDashboard(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId, Guid.NewGuid().ToString().Substring(1, 20), 4).Serialize();
        await PrepareHomeSharingForAdmin(homeId);
        await PrepareDeviceSharing(privilege, deviceId);

        // Act
        var response = await friend.PostAsync(Paths.DashboardsPath, request);

        // Arrange
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static PostDashboardRequest CreateRequest(Guid deviceId, string name, int columns) => new()
    {
        DeviceId = deviceId,
        Name = name,
        Icon = "print-outline",
        Columns = columns,
        Rows = 6,
    };
}