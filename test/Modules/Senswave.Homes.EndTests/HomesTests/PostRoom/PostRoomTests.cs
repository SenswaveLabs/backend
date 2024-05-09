using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;
using System.Net;

namespace Senswave.Homes.EndTests.HomesTests.PostRoom;

[Collection("Sequential")]
public class PostRoomTests(TestApiFactory factory) : BaseHomeTests(factory)
{
    private const string _basePath = "api/homes/homes";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        var homeId = await PostHome();

        var request = new PostRoomRequest()
            .Serialize();

        // Act
        var response = await client.PostAsync($"{_basePath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorking()
    {
        // Arrange
        var client = Factory.CreateClient();

        var homeId = await PostHome();

        var request = new PostRoomRequest
        {
            Name = "Te",
        }
            .Serialize();

        // Act

        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{_basePath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AuthenticatedUserAddsRoom()
    {
        // Arrange
        var client = Factory.CreateClient();

        var homeId = await PostHome();

        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act

        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{_basePath}/{homeId}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task HomeNameAlreadyUserd()
    {
        // Arrange
        var client = Factory.CreateClient();

        var homeId = await PostHome();

        var request = new PostRoomRequest
        {
            Name = "Testowy pokój",
        }.Serialize();

        // Act

        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{_basePath}/{homeId}/rooms", request);
        var response2 = await client.PostAsync($"{_basePath}/{homeId}/rooms", request);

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
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{_basePath}/{Guid.NewGuid()}/rooms", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
