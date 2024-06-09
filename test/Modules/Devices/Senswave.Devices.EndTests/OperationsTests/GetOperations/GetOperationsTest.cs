using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;

namespace Senswave.Devices.EndTests.OperationsTests.GetOperations;

[Collection("Base E2E Tests Collection")]
public class GetOperationsTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        
        // Act
        var path = $"{_baseOperationsPath}";
        var response = await client.GetAsync(path);
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetDeviceOperations()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        await PostBooleanOperation(deviceId);
        await AuthorizeClientAsUser(client);
        var path = $"{_baseOperationsPath}?deviceId={deviceId}";
        var response = await client.GetAsync(path);
        
        // Assert
        Assert.NotNull(response.Content);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<IList<OperationResponseDto>>(responseContent) ?? [];
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(data.Count == 1);
    }

    [Fact]
    public async Task FailedToGetSecondPage()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseOperationsPath}?deviceId={deviceId}&page=2&size=3000");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}