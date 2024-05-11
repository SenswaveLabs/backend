using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;
using System.Net;
using System.Text.Json;

namespace Senswave.Homes.EndTests.HomesTests.PutHomeBroker;

[Collection("Sequential")]
public class PutHomeBrokerTests(TestApiFactory factory) : BaseHomeTests(factory)
{
    private const string _basePath = "api/homes/homes";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        var homeId = await PostHome();

        var request = new PutHomeBrokerRequest()
        {
            BrokerId = Guid.NewGuid()
        }
            .Serialize();

        // Act
        var response = await client.PutAsync($"{_basePath}/{homeId}/broker", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorks()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        var homeId = await PostHome();

        var request = new PutHomeBrokerRequest()
        {
            BrokerId = Guid.NewGuid()
        }
            .Serialize();

        // Act
        var response = await client.PutAsync($"{_basePath}/{homeId}/broker", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPutBrokerForHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        var homeId = await PostHome();

        var brokerId = await PostBroker(client);

        var request = new PutHomeBrokerRequest()
        {
            BrokerId = brokerId
        }
            .Serialize();

        // Act
        var response = await client.PutAsync($"{_basePath}/{homeId}/broker", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }


    public static async Task<Guid> PostBroker(HttpClient client)
    {
        // Arrange
        var request = new PostBrokerRequest()
        {
            Name = Guid.NewGuid().ToString()[..29],
            Description = "Seed Connection",
            Username = "Seed",
            Password = "Seed123!",
            Url = Guid.NewGuid().ToString(),
            ClientName = "Seed Connection",
            Port = 1883,
            Protocol = "tls"
        }.Serialize();

        // Act
        var response = await client.PostAsync("api/datasources/brokers", request);

        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var broker = JsonSerializer.Deserialize<PostBrokerResponse>(content);

        return broker!.Id;
    }
}
