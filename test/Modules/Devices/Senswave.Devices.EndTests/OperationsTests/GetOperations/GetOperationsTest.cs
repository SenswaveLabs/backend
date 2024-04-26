using Senswave.Devices.Api.Operations.Contracts.GetOperations;

namespace Senswave.Devices.EndTests.OperationsTests.GetOperations;

[Collection("Sequential")]
public class GetOperationsTest(TestApiFactory factory): BaseDeviceTest(factory)
{
    private const string basePath = "/api/operations/home";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var homeId = await EnsureUserHasHome();
        
        // Act
        var path = $"{basePath}/{homeId}";
        var response = await client.GetAsync(path);
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHomeOperation()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        var homeId = await EnsureUserHasHome();
        
        // Act
        var path = $"{basePath}/{homeId}";
        var response = await client.GetAsync(path);
        
        // Assert
        Assert.NotNull(response.Content);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<IList<OperationResponseDto>>(responseContent) ?? [];
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(data.Count > 0);
    }

    [Fact]
    public async Task FailedToGetSecondPage()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        var homeId = await EnsureUserHasHome();
        
        // Act
        var path = $"{basePath}/{homeId}?page=2&size=3000";
        var response = await client.GetAsync(path);
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}