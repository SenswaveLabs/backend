using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using System.Net;

namespace Senswave.Homes.EndTests.HomesTests.PostRoom;

[Collection("Base E2E Tests Collection")]
public class PostRoomTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PostRoomRequest()
            .Serialize();

        // Act

        var homeId = await PostHome();
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PostRoomRequest
        {
            Name = "Te",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var homeId = await PostHome();
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AuthenticatedUserAddsRoom()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var homeId = await PostHome();
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task HomeNameAlreadyUserd()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var homeId = await PostHome();
        var response = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);
        var response2 = await client.PostAsync($"{_baseHomesPath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, response2.StatusCode);
    }

    [Fact]
    public async Task InvalidHomeForUser()
    {
        // Arrange
        var client = Factory.CreateClient();

        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseHomesPath}/{Guid.NewGuid()}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
