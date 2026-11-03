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
        var response = await friend.GetAsync(Paths.HomesPathV2);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<HomeV2ListDto>(responseContent) ?? new();

        var homeItem = dto.Homes.FirstOrDefault(x => x.Id == home);
        Assert.NotNull(responseContent);
        Assert.NotNull(homeItem);
        Assert.False(homeItem.IsOwner);
        if (privilege == "Manage")
        {
            Assert.True(homeItem.CanManage);
        }
        else
        {
            Assert.False(homeItem.CanManage);
        }
    }
}

public class HomeV2ItemDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("isOwner")]
    public bool IsOwner { get; set; }

    [JsonPropertyName("canManage")]
    public bool CanManage { get; set; }
}

public class HomeV2ListDto
{
    [JsonPropertyName("items")]
    public HomeV2ItemDto[] Homes { get; set; } = [];
}
