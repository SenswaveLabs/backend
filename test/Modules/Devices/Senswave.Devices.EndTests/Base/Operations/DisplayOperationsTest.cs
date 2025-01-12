using Senswave.Devices.EndTests.Models;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.Base.Operations;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DisplayOperationsTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var path = $"{Paths.OperationsPath}/display?deviceId={deviceId}";

        // Act
        var response = await client.GetAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetDeviceOperations()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        await PostBooleanOperation(deviceId);
        await AuthorizeClientAsUser(client);
        var path = $"{Paths.OperationsPath}/display?deviceId={deviceId}";
        var response = await client.GetAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<OperationListResponse>(responseContent) ?? new();
        Assert.NotNull(responseContent);
        Assert.True(data.Operations.Count() == 1);
    }

    [Fact]
    public async Task FailedToGetSecondPage()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.OperationsPath}/display?deviceId={deviceId}&page=2&size=3000");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(GetDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanGetOperations(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        await PostBooleanOperation(deviceId);
        await PrepareHomeSharingForAdmin(homeId);
        await PrepareDeviceSharing(privilege, deviceId);

        // Act
        var path = $"{Paths.OperationsPath}/display?deviceId={deviceId}";
        var response = await friend.GetAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<OperationListResponse>(responseContent) ?? new();
        Assert.NotNull(responseContent);
        Assert.True(data.Operations.Count() == 1);
    }
}