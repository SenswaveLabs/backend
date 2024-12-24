using Senswave.Homes.EndTests.Models;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;

namespace Senswave.Homes.EndTests.Base.Rooms;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PostRoomTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostRoomRequest()
            .Serialize();

        // Act

        var homeId = await PostHome();
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorking()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostRoomRequest
        {
            Name = "Te",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var homeId = await PostHome();
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanAddRoom()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var homeId = await PostHome();
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task HomeNameAlreadyUsed()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var homeId = await PostHome();
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);
        var response2 = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, response2.StatusCode);
    }

    [Fact]
    public async Task InvalidHomeForUser()
    {
        // Arrange
        var client = CreateClient();

        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseHomesPath}/{Guid.NewGuid()}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserWithManagePrivilegeCanPostRoom()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsAdmin(client);
        var homeId = await PostHome();
        await PrepareHomeSharingForAdmin(homeId, _managePrivilege);

        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task UserWithGetPrivilegeCanNotPostRoom()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsAdmin(client);
        var homeId = await PostHome();
        await PrepareHomeSharingForAdmin(homeId, _displayPrivilege);

        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
