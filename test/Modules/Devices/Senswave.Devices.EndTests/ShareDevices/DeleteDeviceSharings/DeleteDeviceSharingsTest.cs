using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.ShareDevices.DeleteDeviceSharings;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteDeviceSharingsTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var authorizedClient = CreateClient();

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharing(home);
        var device = await PostDevice(home);
        await PrepareHomeSharing(home);
        await PrepareDeviceSharing(_managePrivilege, device);

        // Act
        await AuthorizeClientAsUser(authorizedClient);
        var sharingIds = await GetDeviceSharings(authorizedClient, device);

        var deleteResponse = await client.DeleteAsync($"{_baseDevicesPath}/sharings/{sharingIds[0]}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task OwnerCanDeleteDeviceSharing()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        var device = await PostDevice(home);
        await PrepareHomeSharing(home);
        await PrepareDeviceSharing(_managePrivilege, device);

        var sharingIds = await GetDeviceSharings(client, device);

        // Act
        await AuthorizeClientAsUser(client);
        var deleteResponse = await client.DeleteAsync($"{_baseDevicesPath}/sharings/{sharingIds[0]}");
        var sharingIdsAfterDelete = await GetDeviceSharings(client, device);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.DoesNotContain(sharingIds[0], sharingIdsAfterDelete);
        Assert.True(sharingIds.Count - sharingIdsAfterDelete.Count == 1);
    }
}