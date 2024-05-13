using Senswave.TestInfrastructure.Extensions;

namespace Senswave.Devices.EndTests.OperationsTests.PostOperation;

[Collection("Sequential")]
public class PostOperationTest(TestApiFactory factory): BaseDeviceTest(factory)
{
    private const string _basePath = "api/operations";
    
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PostOperationTestDto().Serialize();
        
        // Act
        var response = await client.PostAsync(_basePath, request);
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        var homeId = await EnsureUserHasHome();

        var emptyNameRequest = CreateRequest(homeId);
        emptyNameRequest.Name = "";

        var wrongBooleanValueConf = CreateRequest(homeId);
        wrongBooleanValueConf.OperationType = "BooleanValue";
        wrongBooleanValueConf.OperationConfiguration =
            "{\"jsonFieldName\": [\"value\"], \"one\": \"1\", \"offValue\": \"0\"}";

        var wrongNumericValueConf = CreateRequest(homeId);
        wrongNumericValueConf.OperationType = "NumberValue";
        wrongNumericValueConf.OperationConfiguration = "{\"jsonFieldName\": [\"value\"],\"type\": \"d\"}";
        
        var wrongTextValueConf = CreateRequest(homeId);
        wrongTextValueConf.OperationType = "TextValue";
        wrongTextValueConf.OperationConfiguration = "";
        
        // Act
        var wrong1 = await client.PostAsync(_basePath, emptyNameRequest.Serialize());
        var wrong2 = await client.PostAsync(_basePath, wrongBooleanValueConf.Serialize());
        var wrong3 = await client.PostAsync(_basePath, wrongNumericValueConf.Serialize());
        var wrong4 = await client.PostAsync(_basePath, wrongTextValueConf.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, wrong1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrong2.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrong3.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrong4.StatusCode);
    }

    [Fact]
    public async Task UserCanNotMakeOperationToNotHisHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        var home = await EnsureUserHasHome(forAdmin:false);

        var request = CreateRequest(home);
        
        // Act
        var response = await client.PostAsync(_basePath, request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanCreateOperation()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        var home = await EnsureUserHasHome();

        var request = CreateRequest(home);
        
        // Act
        var response = await client.PostAsync(_basePath, request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }


    private PostOperationTestDto CreateRequest(Guid homeId)
    {
        return new PostOperationTestDto
        {
            HomeId = homeId,
            IsJsonMatch = true,
            Name = Guid.NewGuid().ToString().Substring(1, 20),
            OperationType = "BooleanValue",
            OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"onValue\": \"1\", \"offValue\": \"0\"}",
            Topic = "home/example-topic"
        };
    }
    
}