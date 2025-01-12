using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.EndTests.Models;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;

namespace Senswave.Homes.EndTests.Base.Homes;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PatchHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchHomeRequest()
            .Serialize();

        // Act
        var id = await PostHome();
        var path = $"{ Paths.HomesPath}/{id}";
        var response = await client.PatchAsync(path, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserMayUpdateHisHome()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchHomeRequest()
        {
            Name = Guid.NewGuid().ToString()
        }.Serialize();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{ Paths.HomesPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task UserMayUpdateLocalization()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchHomeRequest()
        {
            Name = Guid.NewGuid().ToString(),
            Longitude = 1,
            Latitude = 1
        };
        var serializedRequest = request.Serialize();

        var serviceProvider = Factory.Server.Services.GetRequiredService<IServiceProvider>();
        using var scope = serviceProvider.CreateScope();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{ Paths.HomesPath}/{id}", serializedRequest);

        var homeWithLocation = await scope.ServiceProvider
            .GetRequiredService<HomesContext>()
            .Homes
            .Include(x => x.Location)
            .FirstOrDefaultAsync(x => x.Id == id);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(homeWithLocation!.Location!.Longitude, request.Longitude);
        Assert.Equal(homeWithLocation.Location!.Latitude, request.Latitude);
    }

    [Fact]
    public async Task UserCanNotUpdateNotHisHome()
    {
        // Arrange
        var client = CreateClient();
        var fraud = CreateClient();
        var request = new PatchHomeRequest()
        {
            Name = Guid.NewGuid().ToString()
        }.Serialize();

        // Act
        var id = await PostHome();

        await AuthorizeClientAsUser(client);
        await AuthorizeClientAsAdmin(fraud);

        var response = await fraud.PatchAsync($"{ Paths.HomesPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorking()
    {
        // Arrange
        var client = CreateClient();
        var fraud = CreateClient();
        var wrongNameRequest = new PatchHomeRequest()
        {
            Name = "Patch Home Patch Home Patch Home Patch Home Patch Home Patch Home Patch Home"
        }.Serialize();
        var wrongLongitudeRequest = new PatchHomeRequest()
        {
            Longitude = -181
        }.Serialize();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(fraud);
        await AuthorizeClientAsAdmin(client);
        var response1 = await fraud.PatchAsync($"{ Paths.HomesPath}/{id}", wrongNameRequest);
        var response2 = await fraud.PatchAsync($"{ Paths.HomesPath}/{id}", wrongLongitudeRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
    }

    [Fact]
    public async Task FriendWithGetPrivilegeCanNotPatchHome()
    {
        // Arrange
        var friend = CreateClient();
        var home = await PostHome();

        await AuthorizeClientAsAdmin(friend);
        await PrepareHomeSharingForAdmin(home, _displayPrivilege);

        var request = new PatchHomeRequest()
        {
            Name = Guid.NewGuid().ToString()
        }.Serialize();

        // Act
        var response = await friend.PatchAsync($"{ Paths.HomesPath}/{home}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task FriendWithManagePrivilegeCanPatchHome()
    {
        await PrivilegeTestBody(_managePrivilege);
    }

    private async Task PrivilegeTestBody(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        var home = await PostHome();

        await AuthorizeClientAsAdmin(friend);
        await PrepareHomeSharingForAdmin(home, privilege);

        var request = new PatchHomeRequest()
        {
            Name = Guid.NewGuid().ToString()
        }.Serialize();

        // Act
        var response = await friend.PatchAsync($"{ Paths.HomesPath}/{home}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}