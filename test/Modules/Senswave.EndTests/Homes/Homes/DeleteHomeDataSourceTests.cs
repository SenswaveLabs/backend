using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Homes.Homes;

[Trait("Collection", "EndTest")]
public class DeleteHomeDataSourceTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var homeId = await PostHome();
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{homeId}/datasource");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanDeleteDataSourceFromHome()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{homeId}/datasource");
        var queryResponse = await client.GetAsync($"{Paths.HomesPath}/{homeId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, queryResponse.StatusCode);
    }

    [Fact]
    public async Task SubscribtionsAreCleared()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();

        // Act
        await AuthorizeClientAsUser(client);
        var removeOperation = await client.DeleteAsync($"{Paths.OperationsPath}/{operation}");
        var removeDevice = await client.DeleteAsync($"{Paths.DevicesPath}/{device}");
        var removeDataSource = await client.DeleteAsync($"{Paths.HomesPath}/{home}/datasource");
        var queryResponse = await client.GetAsync($"{Paths.HomesPath}/{home}");

        var subscribtionsCount = await context.Subscribtions
            .Where(x => x.BrokerId == broker)
            .CountAsync(default);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, removeOperation.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removeDevice.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removeDataSource.StatusCode);
        Assert.Equal(HttpStatusCode.OK, queryResponse.StatusCode);
        Assert.Equal(0, subscribtionsCount);
    }

    [Fact]
    public async Task DevicesKeepTheirContentAndOperationsAreUnlinked()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var operations = new[] { await PostBooleanOperation(device), await PostNumberOperation(device) };
        var widget = await PostSwitchWidget(operations[0]);
        await SetOperationValue(operations[0], true);

        // Act
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{home}/datasource");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Paths.WidgetsPath}/{widget}")).StatusCode);

        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var dataPoints = await devicesContext.Operations
            .Where(x => operations.Contains(x.Id))
            .Select(x => x.DataPointId)
            .ToListAsync();
        Assert.Equal([null, null], dataPoints);
        Assert.True(await devicesContext.OperationValues.AnyAsync(x => x.OperationId == operations[0]));

        var dataSourcesContext = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
        Assert.False(await dataSourcesContext.Subscribtions.AnyAsync(x => x.BrokerId == broker));
        Assert.True(await dataSourcesContext.Brokers.AnyAsync(x => x.Id == broker));
    }

    [Fact]
    public async Task DataSourceReferenceIsRemoved()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);

        var serviceProvider = Factory.Server.Services.GetService<IServiceProvider>()!;
        using var scope = serviceProvider.CreateScope();
        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{homeId}/datasource");

        var home = await scope.ServiceProvider
            .GetService<HomesContext>()!
            .Homes
            .FirstAsync(h => h.Id == homeId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(home.DataSourceReference);
    }

    [Fact]
    public async Task SecondDeleteReturnsNotFound()
    {
        // Arrange
        var client = await CreateUser();
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);

        // Act
        var first = await client.DeleteAsync($"{Paths.HomesPath}/{homeId}/datasource");
        var second = await client.DeleteAsync($"{Paths.HomesPath}/{homeId}/datasource");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
        Assert.Contains("DataSourceNotFound", await second.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task FriendCannotDeleteBrokerFromHome()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);

        // Act
        await PrepareHomeSharingForAdmin(homeId, "Manage");
        await AuthorizeClientAsAdmin(client);

        var response = await client.DeleteAsync($"{Paths.HomesPath}/{homeId}/datasource");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
