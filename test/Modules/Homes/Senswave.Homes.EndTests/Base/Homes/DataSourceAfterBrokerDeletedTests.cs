using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using System.Text.Json.Nodes;

namespace Senswave.Homes.EndTests.Base.Homes;

[Trait("Collection", "EndTest")]
public class DataSourceAfterBrokerDeletedTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private static readonly TimeSpan DetachTimeout = TimeSpan.FromSeconds(15);

    [Fact]
    public async Task HomeWithDevicesCanGetNewBrokerWithPut()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PrepareHomeWithDevicesAndDeletedBroker(client);
        var newBroker = await PostBroker();
        var request = RequestFactory.CreatePutHomeBroker(newBroker).Serialize();

        // Act
        var response = await client.PutAsync($"{Paths.HomesPath}/{home}/datasource", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await AssertHomeDataSource(client, home, newBroker);
    }

    [Fact]
    public async Task HomeWithDevicesCanGetNewBrokerWithPatch()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PrepareHomeWithDevicesAndDeletedBroker(client);
        var newBroker = await PostBroker();
        var request = RequestFactory.CreatePatchHome();
        request["dataSourceId"] = newBroker;

        // Act
        var response = await client.PatchAsync($"{Paths.HomesPath}/{home}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await AssertHomeDataSource(client, home, newBroker);
    }

    private async Task<Guid> PrepareHomeWithDevicesAndDeletedBroker(HttpClient client)
    {
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        await PostDevice(home);

        var response = await client.DeleteAsync($"{Paths.BrokersPathV2}/{broker}");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var deadline = DateTime.UtcNow + DetachTimeout;

        while (DateTime.UtcNow < deadline)
        {
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<HomesContext>();

            if (!await context.DataSourceReferences.AnyAsync(x => x.HomeId == home))
                return home;

            await Task.Delay(TimeSpan.FromMilliseconds(200));
        }

        Assert.Fail("The home was not detached in time.");
        return home;
    }

    private static async Task AssertHomeDataSource(HttpClient client, Guid home, Guid broker)
    {
        var response = await client.GetAsync($"{Paths.HomesPath}/{home}");
        var json = JsonNode.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(broker.ToString(), json?["dataSource"]?["id"]?.ToString());
    }
}
