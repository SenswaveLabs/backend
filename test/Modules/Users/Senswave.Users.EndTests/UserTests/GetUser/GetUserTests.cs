using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.BaseTest;
using System.Net;

namespace Senswave.Users.EndTests.UserTests.GetUser;

[Collection("Sequential")]
public class GetUserTests(TestApiFactory factory) : BaseFeatureTest(factory)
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
