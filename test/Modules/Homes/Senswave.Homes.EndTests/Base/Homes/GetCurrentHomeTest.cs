using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.Homes;
using System.Net;
using System.Text.Json;

namespace Senswave.Homes.EndTests.Base.Homes;

[Trait("Collection", "EndTest")]
public class GetCurrentHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await PostHome();

        // Act
        var response = await client.GetAsync($"{Paths.HomesPath}/current");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorks()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await PostHome();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.HomesPath}/current?latitude={127}&longitude={-400}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CurrentHomeWithoutLocation()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await PostHome();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.HomesPath}/current");
        var result = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<GetHomeResponse>(result);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(dto?.Id);
    }

    [Fact]
    public async Task CurrentHomeWithoutValidLocation()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await PostHome();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.HomesPath}/current?latitude=77");
        var result = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<GetHomeResponse>(result);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(dto?.Id);
    }

    [Fact]
    public async Task CurrentHomeWithLocation()
    {
        // Arrange
        var (owner, _, _) = await CreateClientWithConsent();
        var (friend, friendEmail, _) = await CreateClientWithConsent();
        var random = new Random();

        var latitude = random.Next(-90, 50);
        var longitude = random.Next(-180, 70);
        var home = await friend.PostHome(longitude, latitude);

        var sharedHome = await owner.PostHome(longitude: 76, latitude: 51);
        var invitation = await owner.PostHomeInvitation(sharedHome, friendEmail);
        await friend.AcceptHomeInvitation(invitation.Password);

        // Act
        var response = await friend.GetAsync($"{Paths.HomesPath}/current?latitude={latitude}&longitude={longitude}");
        var result = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<GetHomeResponse>(result);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(home, dto?.Id);
    }

    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task CurrentHomeIsSharedHome(string privileges)
    {
        // Arrange
        var (owner, _, _) = await CreateClientWithConsent();
        var (friend, friendEmail, _) = await CreateClientWithConsent();
        var random = new Random();

        var latitude = random.Next(-90, 50);
        var longitude = random.Next(-180, 70);
        await friend.PostHome(longitude: 76, latitude: 51);

        var home = await owner.PostHome(longitude, latitude);
        var invitation = await owner.PostHomeInvitation(home, friendEmail, privileges);
        await friend.AcceptHomeInvitation(invitation.Password);

        // Act
        var response = await friend.GetAsync($"{Paths.HomesPath}/current?latitude={latitude}&longitude={longitude}");
        var result = await response.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<GetHomeResponse>(result);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(home, dto?.Id);
    }
}
