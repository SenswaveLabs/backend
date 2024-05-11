using Senswave.Homes.EndTests.HomesTests.PostRoom;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;
using System.Net;
using System.Text.Json;

namespace Senswave.Homes.EndTests;

public class BaseRoomTests(TestApiFactory factory) : BaseHomeTests(factory)
{
    private const string _basePath = "api/homes/homes";

    public async Task<(Guid, Guid)> PostRoom(bool forAdmin = true)
    {
        // Arrange
        var client = Factory.CreateClient();
        if (forAdmin)
            await AuthorizeClientAsAdmin(client);
        else
            await AuthorizeClientAsUser(client);

        var homeId = await PostHome(forAdmin);

        var name = Guid.NewGuid().ToString()[..10]; ;

        var request = new PostRoomRequest
        {
            Name = name,
        }.Serialize();

        // Act
        var response = await client.PostAsync($"{_basePath}/{homeId}/rooms", request);
        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<PostRoomResponse>(responseContent);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(postResponse);

        return (Guid.Parse(homeId), postResponse!.Id);
    }
}
