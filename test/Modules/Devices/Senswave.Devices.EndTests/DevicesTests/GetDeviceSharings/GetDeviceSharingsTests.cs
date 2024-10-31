using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.DevicesTests.GetDeviceSharings;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetDeviceSharingsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharing(home);
        var device = await PostDevice(home);
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid>{device}, new List<string>{"Manage"}));
        
        // Act
        var response = await client.GetAsync($"{_baseDevicesPath}/sharings/{device}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetDeviceSharings()
    {
        // Arrange
        var client = CreateClient();

        await AuthorizeClientAsUser(client);
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharing(home);
        var device = await PostDevice(home);
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid>{device}, new List<string>{"Manage"}));
        
        // Act
        var response = await client.GetAsync($"{_baseDevicesPath}/sharings/{device}");
        var responseDto =
            JsonSerializer.Deserialize<IList<GetDeviceTestResponse>>(await response.Content.ReadAsStringAsync());
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(responseDto);
        Assert.NotEmpty(responseDto);
    }

    



}