using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;
using System.Net;

namespace Senswave.Homes.EndTests.HomesTests.PatchRoom;

[Collection("Sequential")]
public class PatchRoomTest(TestApiFactory factory) : BaseRoomTests(factory)
{
    private const string _basePath = "api/homes/homes";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        var (homeId, roomId) = await PostRoom();

        var request = new PatchRoomRequest()
            .Serialize();

        // Act
        var response = await client.PatchAsync($"{_basePath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var (homeId, roomId) = await PostRoom();

        var request = new PatchRoomRequest
        {
            Name = "Te",
        }.Serialize();

        // Act

        await AuthorizeClientAsAdmin(client);
        var response = await client.PatchAsync($"{_basePath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AuthenticatedUserUpdatesRoom()
    {
        // Arrange
        var client = Factory.CreateClient();

        var (homeId, roomId) = await PostRoom();

        var request = new PatchRoomRequest
        {
            Name = "TestRoom123",
        }.Serialize();

        // Act

        await AuthorizeClientAsAdmin(client);
        var response = await client.PatchAsync($"{_basePath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task CannotPatchToNotHisRoom()
    {
        // Arrange
        var client = Factory.CreateClient();

        var (homeId, roomId) = await PostRoom();

        var request = new PatchRoomRequest
        {
            Name = "Test Room",
        }.Serialize();

        // Act

        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{_basePath}/{homeId}/rooms/{roomId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
