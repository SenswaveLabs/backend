using Senswave.Homes.EndTests.Models;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;
using System.Text.Json;

namespace Senswave.Homes.EndTests.Base.Rooms;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetRoomsTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndPoint()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        await PostRoom(home);
        var path = BaseRoomsPath(home);

        // Act
        var response = await client.GetAsync($"{path}/display");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanGetRoomsInHome()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        await PostRoom(home);
        await PostRoom(home);
        var path = BaseRoomsPath(home);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{path}/display");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<RoomListDto>(responseContent) ?? new();

        Assert.NotNull(responseContent);
        Assert.True(dto.Rooms.Length == 2);
    }

    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task RoomsCanBeGetWithProperPriviliges(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        var home = await PostHome();
        var room = await PostRoom(home);

        await PrepareHomeSharingForAdmin(home, privilege);
        var path = BaseRoomsPath(home);

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.GetAsync($"{path}/display");
        var responseContent = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<RoomListDto>(responseContent) ?? new();
        var id = dto.Rooms.
            Select(x => x.Id)
            .FirstOrDefault();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(responseContent);
        Assert.Single(dto.Rooms);
        Assert.Equal(room, id);
    }
}
