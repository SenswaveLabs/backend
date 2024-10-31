using Senswave.Devices.EndTests.DevicesTests.GetDeviceSharings;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.DevicesTests.DeleteDeviceSharings;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteDeviceSharingsTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = CreateClient();
        var authorizedClient = CreateClient();
        await AuthorizeClientAsUser(authorizedClient);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharing(home);
        var device = await PostDevice(home);
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid>{device}, new List<string>{"Manage"}));

        var sharingIds = await GetDeviceSharings(authorizedClient, device);
        
        var deleteResponse = await client.DeleteAsync($"{_baseDevicesPath}/sharings/{sharingIds[0]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, deleteResponse.StatusCode);
    }
    
    [Fact]
    public async Task UserCanDeleteDeviceSharing()
    {
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharing(home);
        var device = await PostDevice(home);
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid>{device}, new List<string>{"Manage"}));

        var sharingIds = await GetDeviceSharings(client, device);
        
        var deleteResponse = await client.DeleteAsync($"{_baseDevicesPath}/sharings/{sharingIds[0]}");

        var sharingIdsAfterDelete = await GetDeviceSharings(client, device);
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.DoesNotContain(sharingIds[0], sharingIdsAfterDelete);
        Assert.True(sharingIds.Count - sharingIdsAfterDelete.Count == 1);
    }

    
}