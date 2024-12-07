using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Homes.EndTests.ShareHomes.DeleteHomeSharing;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteHomeSharingTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = CreateClient();

        // Act 
        var response = await user.DeleteAsync($"{_baseHomesPath}/sharings/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanRemoveHomeSharings()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        await PrepareHomeSharing(home);

        // Act 
        var getResponse = await user.GetAsync($"{_baseHomesPath}/sharings/{home}");
        var jsonResponse =
            JsonSerializer.Deserialize<List<HomeSharingResponse>>(await getResponse.Content.ReadAsStringAsync());
        Assert.NotNull(jsonResponse);

        var homeSharingId = jsonResponse[0].SharingId;
        var response = await user.DeleteAsync($"{_baseHomesPath}/sharings/{homeSharingId}");
        var getResponseAssert = await user.GetAsync($"{_baseHomesPath}/sharings/{home}");
        var jsonResponseAssert =
            JsonSerializer.Deserialize<List<HomeSharingResponse>>(await getResponseAssert.Content.ReadAsStringAsync());

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponseAssert.StatusCode);
        Assert.NotNull(jsonResponseAssert);
        Assert.Empty(jsonResponseAssert);
    }

    [Fact]
    public async Task DevicesSharingsAreRemoved()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        await PutBrokerForHome(home);
        await PrepareHomeSharing(home);
        var deviceId = await PostDevice(home);
        await PrepareDeviceSharing(_displayPrivilege, deviceId);

        using var scope = Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetService<DevicesContext>();

        // Act 

        var deviceSharingExists = await devicesContext.DeviceSharings
            .Where(x => x.DeviceId == deviceId)
            .AnyAsync();

        var getResponse = await user.GetAsync($"{_baseHomesPath}/sharings/{home}");
        var jsonResponse = JsonSerializer.Deserialize<List<HomeSharingResponse>>(await getResponse.Content.ReadAsStringAsync())!;
        var homeSharingId = jsonResponse[0].SharingId;

        var response = await user.DeleteAsync($"{_baseHomesPath}/sharings/{homeSharingId}");
        var getResponseAssert = await user.GetAsync($"{_baseHomesPath}/sharings/{home}");
        var jsonResponseAssert = JsonSerializer.Deserialize<List<HomeSharingResponse>>(await getResponseAssert.Content.ReadAsStringAsync());

        var deviceSharingDoesNotExist = await devicesContext.DeviceSharings
            .Where(x => x.DeviceId == deviceId)
            .AnyAsync();

        // Assert
        Assert.True(deviceSharingExists);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponseAssert.StatusCode);
        Assert.NotNull(jsonResponseAssert);
        Assert.Empty(jsonResponseAssert); 
        Assert.NotNull(jsonResponse);
        Assert.False(deviceSharingDoesNotExist);
    }
}