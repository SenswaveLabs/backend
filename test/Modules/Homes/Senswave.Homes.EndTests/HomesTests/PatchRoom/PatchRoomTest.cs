using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using System.Net;

namespace Senswave.Homes.EndTests.HomesTests.PatchRoom;

[Collection("Base E2E Tests Collection")]
public class PatchRoomTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchRoomRequest()
            .Serialize();

        // Act
        var homeId = await PostHome();
        var roomId = await PostRoom(homeId);
        var response = await client.PatchAsync($"{_baseHomesPath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchRoomRequest
        {
            Name = "Te",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client); 
        var homeId = await PostHome();
        var roomId = await PostRoom(homeId);
        var response = await client.PatchAsync($"{_baseHomesPath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AuthenticatedUserUpdatesRoom()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchRoomRequest
        {
            Name = "TestRoom123",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var homeId = await PostHome();
        var roomId = await PostRoom(homeId);
        var response = await client.PatchAsync($"{_baseHomesPath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task CannotPatchToNotHisRoom()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchRoomRequest
        {
            Name = "Test Room",
        }.Serialize();

        // Act
        await AuthorizeClientAsAdmin(client);
        var homeId = await PostHome();
        var roomId = await PostRoom(homeId);
        var response = await client.PatchAsync($"{_baseHomesPath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
