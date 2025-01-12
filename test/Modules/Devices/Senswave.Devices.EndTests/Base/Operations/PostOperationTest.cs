using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Operations;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PostOperationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostOperationRequest().Serialize();

        // Act
        var response = await client.PostAsync(Paths.OperationsPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorking()
    {
        // Arrange
        var client = CreateClient();
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        await AuthorizeClientAsUser(client);

        var emptyNameRequest = CreateRequest(deviceId);
        emptyNameRequest.Name = "";

        var wrongBooleanValueConf = CreateRequest(deviceId);
        wrongBooleanValueConf.OperationType = "BooleanValue";
        wrongBooleanValueConf.OperationConfiguration =
            "{\"isJson\": true, \"treatAsString\": true}";

        var wrongNumericValueConf = CreateRequest(deviceId);
        wrongNumericValueConf.OperationType = "NumberValue";
        wrongNumericValueConf.OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": false, \"numericTypeCheck\": true, \"minValue\": 0.0}";

        var wrongTextValueConf = CreateRequest(deviceId);
        wrongTextValueConf.OperationType = "TextValue";
        wrongTextValueConf.OperationConfiguration = "";


        var wrongIntegerValueConf = CreateRequest(deviceId);
        wrongIntegerValueConf.OperationType = "IntegerValue";
        wrongIntegerValueConf.OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": false, \"numericTypeCheck\": true, \"minValue\": 0.0}";

        // Act
        var wrong1 = await client.PostAsync(Paths.OperationsPath, emptyNameRequest.Serialize());
        var wrong2 = await client.PostAsync(Paths.OperationsPath, wrongBooleanValueConf.Serialize());
        var wrong3 = await client.PostAsync(Paths.OperationsPath, wrongNumericValueConf.Serialize());
        var wrong4 = await client.PostAsync(Paths.OperationsPath, wrongTextValueConf.Serialize());
        var wrong5 = await client.PostAsync(Paths.OperationsPath, wrongIntegerValueConf.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, wrong1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrong2.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrong3.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrong4.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrong5.StatusCode);
    }

    [Fact]
    public async Task UserCanNotMakeOperationToNotHisHome()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var request = CreateRequest(deviceId);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanCreateOperation()
    {
        // Arrange
        var client = CreateClient();

        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task TwoDevicesCannotShareTopic()
    {
        // Arrange
        var client = CreateClient();

        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId);

        var duplicateDevice = await PostDevice(homeId);
        var duplicateRequest = CreateRequest(duplicateDevice);
        duplicateRequest.Topic = request.Topic;

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());
        var duplicateResponse = await client.PostAsync(Paths.OperationsPath, duplicateRequest.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task TwoDevicesCannotShareTopicExecutedConcurrently()
    {
        // Arrange
        var client = CreateClient();

        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId);

        var duplicateDevice = await PostDevice(homeId);
        var duplicateRequest = CreateRequest(duplicateDevice);
        duplicateRequest.Topic = request.Topic;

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
    public async Task UserWithProperPrivilegeCanPostOperation(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId);

        await PrepareHomeSharingForAdmin(homeId);
        await PrepareDeviceSharing(privilege, deviceId);

        // Act
        var response = await friend.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(NotManageDevicePrivileges))]
    public async Task UserWithNonProperPrivilegeCanNotPostOperation(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var request = CreateRequest(deviceId);

        await PrepareHomeSharingForAdmin(homeId);
        await PrepareDeviceSharing(privilege, deviceId);

        // Act
        var response = await friend.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static PostOperationRequest CreateRequest(Guid deviceId) => new()
    {
        DeviceId = deviceId,
        Name = Guid.NewGuid().ToString().Substring(1, 20),
        OperationType = "BooleanValue",
        OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"treatAsString\": true}",
        Topic = Guid.NewGuid().ToString()
    };
}