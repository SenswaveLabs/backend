using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Homes.EndTests.Homes.GetHomes;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetHomesTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndPoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync($"{_baseHomesPath}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetHomes()
    {
        // Arrange
        var client = CreateClient();

        // Act
        await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseHomesPath}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<HomeListDto>(responseContent) ?? new();

        Assert.NotNull(responseContent);
        Assert.True(dto.Homes.Length > 0);
    }

    [Fact]
    public async Task GetHomesWithoutDuplicates()
    {
        // Arrange
        var client = CreateClient();

        var home = await PostHome();
        await PrepareHomeSharing(home, _displayPrivilege);
        await PrepareHomeSharing(home, _managePrivilege);

        await PostAdminHome();

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync($"{_baseHomesPath}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<HomeListDto>(responseContent) ?? new();

        Assert.NotNull(responseContent);
        Assert.True(dto.Homes.Length > 0);
        Assert.Distinct(dto.Homes);
    }

    [Fact]
    public async Task FailedToGetNextPage()
    {
        // Arrange
        var client = CreateClient();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseHomesPath}?size=3000&page=2");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task FriendWithGetPrivilegeCanGetHome()
    {
        await PrivilegeTestBody(_displayPrivilege);
    }

    [Fact]
    public async Task FriendWithManagePrivilegeCanGetHome()
    {
        await PrivilegeTestBody(_managePrivilege);
    }

    private async Task PrivilegeTestBody(string privilege)
    {
        // Arrange
        var home = await PostHome();

        await PrepareHomeSharing(home, privilege);
        var friend = CreateClient();

        await AuthorizeClientAsAdmin(friend);

        // Act
        var response = await friend.GetAsync($"{_baseHomesPath}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<HomeListDto>(responseContent) ?? new();

        var ids = dto.Homes.Select(x => x.Id);
        Assert.NotNull(responseContent);
        Assert.True(dto.Homes.Length > 0);
        Assert.Contains(home, ids);
    }
}