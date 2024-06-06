using Senswave.Devices.Api.Operations.Contracts.PatchOperation;
using Senswave.TestInfrastructure.BaseTest;
using Senswave.TestInfrastructure.Extensions;

namespace Senswave.Devices.EndTests.OperationsTests.PatchOperation;

[Collection("Sequential")]
public class PatchOperationTest(TestApiFactory factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = Factory.CreateClient();
        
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
        var user = Factory.CreateClient();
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
        var user = Factory.CreateClient();
        await AuthorizeClientAsUser(user);
        
        var guids = await BaseGuids();
        
        var tooLongName = CreateRequest(guids["device"]);
        tooLongName.Name = Guid.NewGuid().ToString() + Guid.NewGuid().ToString();
        
        var incorrectConf = CreateRequest(guids["device"]);
        incorrectConf.OperationConfiguration =
            "{\"jsonFieldName\": [\"value\"], \"treatAsString\": true, \"onalue\": \"1\", \"oValue\": \"0\"}";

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
        var user = Factory.CreateClient();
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
        var user = Factory.CreateClient();
        await AuthorizeClientAsUser(user);
        
        var guids = await BaseGuids();
        var request = CreateRequest(guids["device"]);

        // Act
        var response = await user.PatchAsync($"{_baseOperationsPath}/{Guid.NewGuid()}", request.Serialize());
        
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


    private PatchOperationTestDto CreateRequest(Guid deviceId)
        => new PatchOperationTestDto
        {
            DeviceId = deviceId,
            IsJsonMatch = true,
            Name = "Operation: " + Guid.NewGuid(),
            OperationConfiguration =
                "{\"jsonFieldName\": [\"value\"], \"treatAsString\": true, \"onValue\": \"1\", \"offValue\": \"0\"}",
            OperationType = "BooleanValue",
            Topic = "topic/" + Guid.NewGuid()
        };
}