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
        var (home, device) = await Arrange();
        var request = CreateBooleanOperationRequest(device);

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
        var (home, device) = await Arrange();
        var emptyNameRequest = CreateBooleanOperationRequest(device);
        emptyNameRequest["name"] = "";

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, emptyNameRequest.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanCreateBooleanOperation()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await Arrange();
        var request = CreateBooleanOperationRequest(device);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanCreateIntegerOperation()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await Arrange();
        var request = new JsonObject()
        {
            ["deviceId"] = device,
            ["name"] = Guid.NewGuid().ToString(),
            ["type"] = "IntegerValue",
            ["configuration"] = new JsonObject()
            {
                ["jsonNames"] = new JsonArray("value"),
                ["isJson"] = true,
                ["min"] = 0,
                ["max"] = 100
            },
            ["topic"] = Guid.NewGuid().ToString()
        };

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanCreateNumberOperation()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await Arrange();
        var request = new JsonObject()
        {
            ["deviceId"] = device,
            ["name"] = Guid.NewGuid().ToString(),
            ["type"] = "NumberValue",
            ["configuration"] = new JsonObject()
            {
                ["jsonNames"] = new JsonArray("value"),
                ["isJson"] = true,
                ["min"] = 0.0,
                ["max"] = 100.0,
                ["decimalSeparator"] = "."
            },
            ["topic"] = Guid.NewGuid().ToString()
        };

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanCreateNumberOperationNoJson()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await Arrange();
        var request = new JsonObject()
        {
            ["deviceId"] = device,
            ["name"] = Guid.NewGuid().ToString(),
            ["type"] = "NumberValue",
            ["configuration"] = new JsonObject()
            {
                ["min"] = -100.0,
                ["max"] = 100.0,
                ["decimalSeparator"] = ","
            },
            ["topic"] = Guid.NewGuid().ToString()
        };

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanCreateTextOperation()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await Arrange();
        var request = new JsonObject()
        {
            ["deviceId"] = device,
            ["name"] = Guid.NewGuid().ToString(),
            ["type"] = "TextValue",
            ["configuration"] = new JsonObject()
            {
                ["jsonNames"] = new JsonArray("value"),
                ["isJson"] = true,
            },
            ["topic"] = Guid.NewGuid().ToString()
        };

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task TopicCanNotBeSharedBetweenDevices()
    {
        // Arrange
        var client = CreateClient();
        var (home, device) = await Arrange();
        var duplicateDevice = await PostDevice(home);

        var request = CreateBooleanOperationRequest(device);
        var duplicateRequest = CreateBooleanOperationRequest(duplicateDevice);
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
        var (home, device) = await Arrange();
        var duplicateDevice = await PostDevice(home);

        var request = CreateBooleanOperationRequest(device);
        var duplicateRequest = CreateBooleanOperationRequest(duplicateDevice);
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
        var (home, device) = await Arrange();
        var request = CreateBooleanOperationRequest(device);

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
        var (home, device) = await Arrange();
        var request = CreateBooleanOperationRequest(device);

        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<(Guid, Guid)> Arrange()
    {
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        return (homeId, deviceId);
    }

    private static JsonObject CreateBooleanOperationRequest(Guid deviceId) => new()
    {
        ["deviceId"] = deviceId,
        ["name"] = Guid.NewGuid().ToString(),
        ["type"] = "BooleanValue",
        ["configuration"] = new JsonObject()
        {
            ["jsonNames"] = new JsonArray("value"),
            ["isJson"] = true
        },
        ["topic"] = Guid.NewGuid().ToString()
    };
}