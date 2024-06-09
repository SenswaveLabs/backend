using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using System.Net;

namespace Senswave.Users.EndTests.UserTests.GetUser;

[Collection("Base E2E Tests Collection")]
public class GetUserTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var response = await client.GetAsync(_baseUsersPath);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanRetriveBasicInformation()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(_baseUsersPath);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
