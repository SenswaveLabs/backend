using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Operations;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class CreateOperationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await CreateDeviceForTest();
        var request = CreateRequest(device);

        // Act
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidationIsWorking()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await CreateDeviceForTest();
        var emptyNameRequest = CreateRequest(device);
        emptyNameRequest["name"] = "";

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, emptyNameRequest.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task BooleanOperationCanBeCreatedByOwner()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await CreateDeviceForTest();
        var request = CreateRequest(device);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    //TODO: Test per operation type

    [Fact]
    public async Task TopicCanNotBeSharedBetweenDevices()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await CreateDeviceForTest();
        var duplicateDevice = await PostDevice(home);

        var request = CreateRequest(device);
        var duplicateRequest = CreateRequest(duplicateDevice);
        duplicateRequest["topic"] = request["topic"]!.GetValue<string>();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());
        var duplicateResponse = await client.PostAsync(Paths.OperationsPath, duplicateRequest.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task TopicCanNotBeSharedBetweenDevicesExecutedConcurrently()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await CreateDeviceForTest();
        var duplicateDevice = await PostDevice(home);

        var request = CreateRequest(device);
        var duplicateRequest = CreateRequest(duplicateDevice);
        duplicateRequest["topic"] = request["topic"]!.GetValue<string>();

        // Act
        await AuthorizeClientAsUser(client);

        var responseTask = client
            .PostAsync(Paths.OperationsPath, request.Serialize());

        var duplicateResponseTask = client
            .PostAsync(Paths.OperationsPath, duplicateRequest.Serialize());

        var responses = await Task.WhenAll(responseTask, duplicateResponseTask);

        // Assert
        Assert.Contains(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Contains(responses, r => r.StatusCode == HttpStatusCode.Conflict || r.StatusCode == HttpStatusCode.InternalServerError);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task FriendCanCreateOperation(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        var (home, device) = await CreateDeviceForTest();
        var request = CreateRequest(device);

        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(NotManageDevicePrivileges))]
    public async Task FriendCanNotCreateOperation(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        var (home, device) = await CreateDeviceForTest();
        var request = CreateRequest(device);

        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<(Guid, Guid)> CreateDeviceForTest()
    {
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        return (homeId, deviceId);
    }

    private static JsonObject CreateRequest(Guid deviceId) => new()
    {
        ["deviceId"] = deviceId,
        ["name"] = Guid.NewGuid().ToString().Substring(1, 20),
        ["type"] = "BooleanValue",
        ["configuration"] = new JsonObject()
        {
            ["jsonNames"] = new JsonArray("value"),
            ["isJson"] = true
        },
        ["topic"] = Guid.NewGuid().ToString()
    };
}