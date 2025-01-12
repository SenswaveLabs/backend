using Senswave.Homes.EndTests.Models;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;

namespace Senswave.Homes.EndTests.Base.Rooms;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PatchRoomTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchRoomRequest()
            .Serialize();

        // Act
        var homeId = await PostHome();
        var roomId = await PostRoom(homeId);
        var response = await client.PatchAsync($"{ Paths.HomesPath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorking()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchRoomRequest
        {
            Name = "Te",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var homeId = await PostHome();
        var roomId = await PostRoom(homeId);
        var response = await client.PatchAsync($"{ Paths.HomesPath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AuthenticatedUserUpdatesRoom()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchRoomRequest
        {
            Name = "TestRoom123",
        }.Serialize();

        // Act
        var homeId = await PostHome();
        var roomId = await PostRoom(homeId);

        await AuthorizeClientAsUser(client);

        var response = await client.PatchAsync($"{ Paths.HomesPath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task CannotPatchToNotHisRoom()
    {
        // Arrange
        var client = CreateClient();
        var request = new PatchRoomRequest
        {
            Name = "Test Room",
        }.Serialize();

        // Act
        await AuthorizeClientAsAdmin(client);
        var homeId = await PostHome();
        var roomId = await PostRoom(homeId);
        var response = await client.PatchAsync($"{ Paths.HomesPath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserWithManagePrivilegeCanPatchRoom()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsAdmin(client);
        var homeId = await PostHome();
        await PrepareHomeSharingForAdmin(homeId, _managePrivilege);
        var roomId = await PostRoom(homeId);

        var request = new PatchRoomRequest
        {
            Name = "TestRoom123",
        }.Serialize();

        // Act
        var response = await client.PatchAsync($"{ Paths.HomesPath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task UserWithGetPrivilegeCanNotPatchRoom()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsAdmin(client);
        var homeId = await PostHome();
        await PrepareHomeSharingForAdmin(homeId, _displayPrivilege);
        var roomId = await PostRoom(homeId);

        var request = new PatchRoomRequest
        {
            Name = "TestRoom123",
        }.Serialize();

        // Act
        var response = await client.PatchAsync($"{ Paths.HomesPath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
