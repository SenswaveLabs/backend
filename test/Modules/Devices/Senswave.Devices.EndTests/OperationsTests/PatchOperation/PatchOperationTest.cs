using System.ComponentModel;
using System.Runtime.Serialization;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.OperationsTests.PatchOperation;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PatchOperationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = CreateClient();

        var guids = await BaseGuids();
        var request = CreateRequest(guids["device"]);

        // Act
        var response = await user.PatchAsync($"{_baseOperationsPath}/{guids["operation"]}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

    }

    [Fact]
    public async Task UserCanPatchOperation()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var guids = await BaseGuids();
        var request = CreateRequest(guids["device"]);

        // Act
        var response = await user.PatchAsync($"{_baseOperationsPath}/{guids["operation"]}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorking()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var guids = await BaseGuids();

        var tooLongName = CreateRequest(guids["device"]);
        tooLongName.Name = Guid.NewGuid().ToString() + Guid.NewGuid().ToString();

        var incorrectConf = CreateRequest(guids["device"]);
        incorrectConf.OperationConfiguration =
            "{\"isJson\": true, \"treatAsString\": true}";

        var operationTypeNotExists = CreateRequest(guids["device"]);
        operationTypeNotExists.OperationType = "Non-existing";

        // Act
        var response1 = await user.PatchAsync($"{_baseOperationsPath}/{guids["operation"]}", tooLongName.Serialize());
        var response2 = await user.PatchAsync($"{_baseOperationsPath}/{guids["operation"]}", incorrectConf.Serialize());
        var response3 = await user.PatchAsync($"{_baseOperationsPath}/{guids["operation"]}", operationTypeNotExists.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response3.StatusCode);
    }

    [Fact]
    public async Task CanNotChangeToDeviceFromAnotherHome()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var guids = await BaseGuids();
        var anotherGuids = await BaseGuids();
        var deviceFromHomeId = await PostDevice(guids["home"]);

        var deviceNotFromHome = CreateRequest(anotherGuids["device"]);
        var deviceFromHome = CreateRequest(deviceFromHomeId);

        // Act
        var correct = await user.PatchAsync($"{_baseOperationsPath}/{guids["operation"]}", deviceFromHome.Serialize());
        var wrong = await user.PatchAsync($"{_baseOperationsPath}/{guids["operation"]}", deviceNotFromHome.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, correct.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, wrong.StatusCode);
    }

    [Fact]
    public async Task CanNotPatchNoExistsingOperation()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var guids = await BaseGuids();
        var request = CreateRequest(guids["device"]);

        // Act
        var response = await user.PatchAsync($"{_baseOperationsPath}/{Guid.NewGuid()}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanPatchOperation(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var guids = await BaseGuids();
        var request = CreateRequest(guids["device"]);

        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { guids["device"] }, new List<string> { privilege }));

        // Act
        var response = await friend.PatchAsync($"{_baseOperationsPath}/{guids["operation"]}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Theory]
    [InlineData(_getPrivilege)]
    [InlineData(_invokePrivilege)]
    public async Task UserWithNonProperPrivilegeCanNotPatchOperation(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var guids = await BaseGuids();
        var request = CreateRequest(guids["device"]);

        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { guids["device"] }, new List<string> { privilege }));

        // Act
        var response = await friend.PatchAsync($"{_baseOperationsPath}/{guids["operation"]}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<IDictionary<string, Guid>> BaseGuids()
    {
        var home = await PostHome();
        var broker = await PostBroker();

        await PutBrokerForHome(broker, home);

        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);

        return new Dictionary<string, Guid>
        {
            { "home", home }, { "device", device }, {"operation", operation}
        };
    }


    private static PatchOperationTestDto CreateRequest(Guid deviceId) => new()
    {
        DeviceId = deviceId,
        IsJsonMatch = true,
        Name = "Operation: " + Guid.NewGuid(),
        OperationConfiguration =
                "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"treatAsString\": true, \"onValue\": \"1\", \"offValue\": \"0\"}",
        OperationType = "BooleanValue",
        Topic = "topic/" + Guid.NewGuid()
    };
}