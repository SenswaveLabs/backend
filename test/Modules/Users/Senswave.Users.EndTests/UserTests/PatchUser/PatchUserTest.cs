using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using System.Net;

namespace Senswave.Users.EndTests.UserTests.PatchUser;

[Collection("Base E2E Tests Collection")]
public class PatchUserTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var response = await client.PatchAsync($"{_baseUsersPath}/settings", new StringContent(""));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanUpdateHisProfile()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new
        {
            Language = "pl",
            Theme = "dark"
        }.Serialize();


        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{_baseUsersPath}/settings", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task ValidationIsWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new
        {
            Language = "234sd",
            Theme = "LDSFGS"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{_baseUsersPath}/settings", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
