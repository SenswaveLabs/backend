using System.Net;
using System.Text.Json;
using Senswave.DataSources.Api.Brokers.Brokers.GetSubscribtions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using Senswave.TestInfrastructure.TestSetup.Models.DataSources;

namespace Senswave.DataSources.EndTests.Base.Brokers;

[Trait("Collection", "EndTest")]
public class GetSubscribtionsV2EndTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();

        // Act
        var response = await client.GetAsync(Paths.SubscribtionsPathV2(broker));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanFetchSubscribtions()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        await PrepareSubscribtion(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(Paths.SubscribtionsPathV2(broker));
        var responseContent = await response.Content.ReadAsStringAsync();
        var subscribtions = JsonSerializer.Deserialize<GetSubscribtionsResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(subscribtions.Items);
    }

    [Fact]
    public async Task NotOwnerGetsEmptyList()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        await PrepareSubscribtion(broker);

        // Act
        await AuthorizeClientAsAdmin(client); // Admin doesn't own this broker
        var response = await client.GetAsync(Paths.SubscribtionsPathV2(broker));
        var responseContent = await response.Content.ReadAsStringAsync();
        var subscribtions = JsonSerializer.Deserialize<GetSubscribtionsResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(subscribtions.Items);
    }

    [Fact]
    public async Task ReturnsCorrectSubscribtionData()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var topic = $"sensor/{Guid.NewGuid()}/data";
        await PrepareSubscribtion(broker, topic);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(Paths.SubscribtionsPathV2(broker));
        var responseContent = await response.Content.ReadAsStringAsync();
        var subscribtions = JsonSerializer.Deserialize<GetSubscribtionsResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = Assert.Single(subscribtions.Items);
        Assert.Equal(topic, item.Topic);
        Assert.NotEqual(Guid.Empty, item.Id);
    }

    [Fact]
    public async Task ReturnsMultipleSubscribtions()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();

        for (var i = 0; i < 3; i++)
            await PrepareSubscribtion(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(Paths.SubscribtionsPathV2(broker));
        var responseContent = await response.Content.ReadAsStringAsync();
        var subscribtions = JsonSerializer.Deserialize<GetSubscribtionsResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, subscribtions.Items.Count());
    }

    [Fact]
    public async Task PaginationReturnsEmptyListForOutOfBoundsPage()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        await PrepareSubscribtion(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.SubscribtionsPathV2(broker)}?page=2");
        var responseContent = await response.Content.ReadAsStringAsync();
        var subscribtions = JsonSerializer.Deserialize<GetSubscribtionsResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(subscribtions.Items);
    }

    [Fact]
    public async Task ValidationFailsForInvalidPage()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.SubscribtionsPathV2(broker)}?page=-1");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ReturnsNotFoundForNonExistentBroker()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var nonExistentBrokerId = Guid.NewGuid();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(Paths.SubscribtionsPathV2(nonExistentBrokerId));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PaginationReturnsCorrectPage()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();

        for (var i = 0; i < 5; i++)
            await PrepareSubscribtion(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.SubscribtionsPathV2(broker)}?page=1&size=3");
        var responseContent = await response.Content.ReadAsStringAsync();
        var subscribtions = JsonSerializer.Deserialize<GetSubscribtionsResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, subscribtions.Items.Count());
    }

    [Fact]
    public async Task OwnerBrokerWithoutSubscribtionsReturnsEmptyList()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(Paths.SubscribtionsPathV2(broker));
        var responseContent = await response.Content.ReadAsStringAsync();
        var subscribtions = JsonSerializer.Deserialize<GetSubscribtionsResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(subscribtions.Items);
    }
}
