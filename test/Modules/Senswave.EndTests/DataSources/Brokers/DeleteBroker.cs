using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.DataSources.Brokers;

[Trait("Collection", "EndTest")]
public class DeleteBroker(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var guid = Guid.NewGuid();

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{guid}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanDeleteBroker()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        await AuthorizeClientAsUser(client);
        var id = await PostBroker();

        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{id}");
        var getResponse = await client.GetAsync($"{Paths.BrokersPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task UserCanDeleteBrokerUsedByHomeWithOperations()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var operations = new[] { await PostBooleanOperation(device), await PostNumberOperation(device) };
        await SetOperationValue(operations[0], true);

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await GetHomeDataSourceId(client, home));

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var dataPoints = await context.Operations
            .Where(x => operations.Contains(x.Id))
            .Select(x => x.DataPointId)
            .ToListAsync();
        Assert.Equal([null, null], dataPoints);
        Assert.True(await context.OperationValues.AnyAsync(x => x.OperationId == operations[0]));
    }

    [Fact]
    public async Task SecondDeleteOfBrokerReturnsNotFound()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        await client.DeleteAsync($"{Paths.BrokersPath}/{broker}");

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task OtherUserCanNotDeleteBroker()
    {
        // Arrange
        var client = await AuthorizedUser();
        var intruder = await AuthorizedIntruder();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);

        // Act
        var response = await intruder.DeleteAsync($"{Paths.BrokersPath}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Paths.BrokersPath}/{broker}")).StatusCode);
        Assert.Equal(broker, await GetHomeDataSourceId(client, home));
    }

    [Fact]
    public async Task HomeCanGetNewBrokerAfterItsBrokerIsDeleted()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PostDevice(home);
        await client.DeleteAsync($"{Paths.BrokersPath}/{broker}");
        var newBroker = await PostBroker();

        // Act
        var response = await client.PutAsync($"{Paths.HomesPath}/{home}/datasource",
            RequestFactory.CreatePutHomeBroker(newBroker).Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(newBroker, await GetHomeDataSourceId(client, home));
    }

    private static async Task<Guid?> GetHomeDataSourceId(HttpClient client, Guid homeId)
    {
        var response = await client.GetAsync($"{Paths.HomesPath}/{homeId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var home = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;

        return home["dataSource"]?["id"]?.GetValue<Guid>();
    }
}
