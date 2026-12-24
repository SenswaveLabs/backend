using Moq;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Homes.Homes;

[Trait("Collection", "EndTest")]
public class GetHomesV2DataSourceStateTests(WorkingClientProxyEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<WorkingClientProxyEnvironment>
{
    [Fact]
    public async Task StatesOfAllHomesAreReadWithOneRequest()
    {
        // Arrange
        var (client, _, _) = await CreateClientWithConsent();
        var brokers = new Dictionary<Guid, Guid>();

        for (var i = 0; i < 3; i++)
        {
            var home = await client.PostHome();
            var broker = await PostBrokerAs(client);
            var assigned = await client.PutAsync(
                $"{Paths.HomesPath}/{home}/datasource",
                RequestFactory.CreatePutHomeBroker(broker).Serialize());
            Assert.Equal(HttpStatusCode.NoContent, assigned.StatusCode);
            brokers.Add(home, broker);
        }

        // Act
        var response = await client.GetAsync(Paths.HomesPathV2);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var homes = JsonSerializer.Deserialize<HomeV2ListDto>(await response.Content.ReadAsStringAsync())!.Homes;
        Assert.Equal(3, homes.Length);
        Assert.All(homes, home =>
        {
            Assert.Equal(brokers[home.Id], home.DataSource!.Id);
            Assert.Equal("Working", home.DataSource.State);
            Assert.NotEmpty(home.DataSource.Name);
        });
        factory.Proxy.Verify(
            x => x.ClientStates(
                It.Is<IReadOnlyCollection<Guid>>(ids => ids.Order().SequenceEqual(brokers.Values.Order())),
                It.IsAny<CancellationToken>()),
            Times.Once);
        factory.Proxy.Verify(x => x.ClientState(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task HomesAreListedWhenStatesCannotBeRead()
    {
        // Arrange
        var (client, _, _) = await CreateClientWithConsent();
        var home = await client.PostHome();
        var broker = await PostBrokerAs(client);
        var assigned = await client.PutAsync(
            $"{Paths.HomesPath}/{home}/datasource",
            RequestFactory.CreatePutHomeBroker(broker).Serialize());
        Assert.Equal(HttpStatusCode.NoContent, assigned.StatusCode);
        factory.Proxy
            .Setup(x => x.ClientStates(
                It.Is<IReadOnlyCollection<Guid>>(ids => ids.Contains(broker)),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The worker does not answer."));

        // Act
        var response = await client.GetAsync(Paths.HomesPathV2);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var listed = Assert.Single(
            JsonSerializer.Deserialize<HomeV2ListDto>(await response.Content.ReadAsStringAsync())!.Homes);
        Assert.Equal(home, listed.Id);
        Assert.Equal(broker, listed.DataSource!.Id);
        Assert.Equal("Empty", listed.DataSource.State);
    }

    private static async Task<Guid> PostBrokerAs(HttpClient client)
    {
        var response = await Tests.PostBrokerNoChecksPreLogged(client);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync())!["id"]!.GetValue<Guid>();
    }
}
