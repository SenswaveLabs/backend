using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Infrastructure;
using Senswave.EndTests.DataSources;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.EndTests.Homes.Homes;

[Trait("Collection", "EndTest")]
public class HomeDataSourceFailedUnlinkTests(FailingUnlinkEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<FailingUnlinkEnvironment>
{
    [Fact]
    public async Task DeleteKeepsTheDataSource()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (home, broker) = await PostHomeWithOperation();

        // Act
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{home}/datasource");

        // Assert
        await AssertDataSourceStays(response, home, broker);
    }

    [Fact]
    public async Task PatchKeepsTheDataSource()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (home, broker) = await PostHomeWithOperation();
        var request = RequestFactory.CreatePatchHome();
        request["dataSourceId"] = await PostBroker();

        // Act
        var response = await client.PatchAsync($"{Paths.HomesPath}/{home}", request.Serialize());

        // Assert
        await AssertDataSourceStays(response, home, broker);
    }

    private async Task<(Guid Home, Guid Broker)> PostHomeWithOperation()
    {
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        await PostBooleanOperation(await PostDevice(home));
        return (home, broker);
    }

    private async Task AssertDataSourceStays(HttpResponseMessage response, Guid home, Guid broker)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("\"FailedToCleanSubscribtionsForDataSource\"", await response.Content.ReadAsStringAsync());

        using var scope = Factory.Server.Services.CreateScope();
        var homesContext = scope.ServiceProvider.GetRequiredService<HomesContext>();
        Assert.True(await homesContext.DataSourceReferences.AnyAsync(x => x.HomeId == home && x.DataSourceId == broker));

        var dataSourcesContext = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
        Assert.True(await dataSourcesContext.Subscribtions.AnyAsync(x => x.BrokerId == broker));
    }
}
