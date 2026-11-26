using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using Senswave.TestInfrastructure.TestSetup.Models.Homes;

namespace Senswave.Homes.EndTests.Base.Homes;

[Trait("Collection", "EndTest")]
public class GetHomesV2Test(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var response = await client.GetAsync(Paths.HomesPathV2);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetHomes_WhenHomesExist_ReturnsOkWithHomes()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(Paths.HomesPathV2);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<HomeListDto>(responseContent) ?? new();

        Assert.NotNull(responseContent);
        Assert.True(dto.Homes.Length > 0);
    }

    [Fact]
    public async Task GetHomes_WhenNoHomesFound_ReturnsOkWithEmptyList()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        await AuthorizeClientAsIntruder(client);
        var response = await client.GetAsync(Paths.HomesPathV2);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<HomeListDto>(responseContent) ?? new();

        Assert.NotNull(responseContent);
        Assert.Empty(dto.Homes);
    }

    [Fact]
    public async Task GetHomes_WhenPageOutOfBounds_ReturnsOkWithEmptyList()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.HomesPathV2}?size=3000&page=999");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<HomeListDto>(responseContent) ?? new();

        Assert.NotNull(responseContent);
        Assert.Empty(dto.Homes);
    }

    [Fact]
    public async Task OwnerGetsHomeWithOwnerPermissions()
    {
        // Arrange
        var home = await PostHome();
        var client = CreateUnauthorizedClient();

        // Act
        await AuthorizeClientAsUser(client);
        var homeItem = await FindHome(client, home);

        // Assert
        Assert.NotNull(homeItem);
        Assert.True(homeItem.Permissions.Owns);
        Assert.True(homeItem.Permissions.Manages);
    }

    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task FriendCanGetHome(string privilege)
    {
        // Arrange
        var home = await PostHome();
        await PrepareHomeSharingForAdmin(home, privilege);
        var friend = CreateUnauthorizedClient();

        // Act
        await AuthorizeClientAsAdmin(friend);
        var homeItem = await FindHome(friend, home);

        // Assert
        Assert.NotNull(homeItem);
        Assert.False(homeItem.Permissions.Owns);
        if (privilege == "Manage")
        {
            Assert.True(homeItem.Permissions.Manages);
        }
        else
        {
            Assert.False(homeItem.Permissions.Manages);
        }
    }

    /// <summary>
    /// Pages through GET v2/homes until the home is found. The shared test users own many homes
    /// (sorted by name), so a new home is not guaranteed to be on the first page.
    /// </summary>
    private static async Task<HomeV2ItemDto?> FindHome(HttpClient client, Guid homeId)
    {
        const int size = 50;
        for (var page = 1; ; page++)
        {
            var response = await client.GetAsync($"{Paths.HomesPathV2}?page={page}&size={size}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var dto = JsonSerializer.Deserialize<HomeV2ListDto>(await response.Content.ReadAsStringAsync()) ?? new();
            var home = dto.Homes.FirstOrDefault(x => x.Id == homeId);
            if (home is not null || dto.Homes.Length < size)
                return home;
        }
    }
}

public class HomeV2ItemDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("permissions")]
    public HomeV2PermissionsDto Permissions { get; set; } = new();
}

public class HomeV2PermissionsDto
{
    [JsonPropertyName("manages")]
    public bool Manages { get; set; }

    [JsonPropertyName("owns")]
    public bool Owns { get; set; }
}

public class HomeV2ListDto
{
    [JsonPropertyName("items")]
    public HomeV2ItemDto[] Homes { get; set; } = [];
}
