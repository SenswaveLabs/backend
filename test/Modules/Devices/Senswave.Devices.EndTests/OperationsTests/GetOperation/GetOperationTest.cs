namespace Senswave.Devices.EndTests.OperationsTests.GetOperation;

[Collection("Sequential")]
public class GetOperationTest(TestApiFactory factory): BaseDeviceTest(factory)
{
    private const string basePath = "api/operations";
    
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var operationId = await EnsureUserHasOperation();
        
        // Act
        var path = $"{basePath}/{operationId}";
        var response = await client.GetAsync(path);
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisOperation()
    {
        // Arrange
        var client = Factory.CreateClient();
        var operationId = await EnsureUserHasOperation();
        await AuthorizeClientAsAdmin(client);
        
        // Act
        var path = $"{basePath}/{operationId}";
        var response = await client.GetAsync(path);
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotGetNotHisOperation()
    {
        // Arrange
        var stealer = Factory.CreateClient();
        var operationId = await EnsureUserHasOperation();
        await AuthorizeClientAsUser(stealer);
        
        // Act
        var path = $"{basePath}/{operationId}";
        var response = await stealer.GetAsync(path);
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}