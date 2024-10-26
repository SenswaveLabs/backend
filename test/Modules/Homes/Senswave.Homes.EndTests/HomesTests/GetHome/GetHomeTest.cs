using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Homes.EndTests.HomesTests.GetHome;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var id = await PostHome();
        var response = await client.GetAsync($"{_baseHomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserMayGetHisHome()
    {        
        // Arrange
        var client = CreateClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseHomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanNotGetAnotherUserHome()
    {        
        // Arrange
        var client = CreateClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync($"{_baseHomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserShouldGetListOfRoomsAvailableInHome()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var room = await PostRoom(home);

        await AuthorizeClientAsUser(client);
        
        var response = await client.GetAsync($"{_baseHomesPath}/{home}");
        var homeDto = JsonSerializer.Deserialize<GetHomeResponse>(await response.Content.ReadAsStringAsync());
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(homeDto);
        Assert.NotEmpty(homeDto.Rooms);
        Assert.NotEqual(room, homeDto.Rooms.First().RoomId);
    }

    [Fact]
    public async Task FriendWithGetPrivilegeCanGetHome()
    {
        await PrivilegeTestBody(_getPrivilege);
    }
    
    
    [Fact]
    public async Task FriendWithManagePrivilegeCanGetHome()
    {
        await PrivilegeTestBody(_managePrivilege);
    }
    
    private async Task PrivilegeTestBody(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        var home = await PostHome();

        await PrepareHomeSharing(home, privilege);
        await AuthorizeClientAsAdmin(friend);
        
        // Act
        await AuthorizeClientAsUser(friend);
        var response = await friend.GetAsync($"{_baseHomesPath}/{home}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}