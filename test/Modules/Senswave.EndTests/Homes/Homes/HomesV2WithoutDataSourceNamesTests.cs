using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Homes.Homes;

[Trait("Collection", "EndTest")]
public class HomesV2WithoutDataSourceNamesTests(UnavailableBrokersEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<UnavailableBrokersEnvironment>
{
    [Fact]
    public async Task HomeAndListAnswerWithAnEmptyName()
    {
        // Arrange
        var (client, _, _) = await CreateClientWithConsent();
        var home = await client.PostHome();
        var dataSource = Guid.NewGuid();
        await AddDataSourceReference(home, dataSource);

        // Act
        var single = await client.GetAsync($"{Paths.HomesPathV2}/{home}");
        var list = await client.GetAsync(Paths.HomesPathV2);

        // Assert
        Assert.Equal(HttpStatusCode.OK, single.StatusCode);
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        var listed = Assert.Single(JsonNode.Parse(await list.Content.ReadAsStringAsync())!["items"]!.AsArray());
        Assert.All(
            [JsonNode.Parse(await single.Content.ReadAsStringAsync())!, listed!],
            item =>
            {
                var listedSource = Assert.Single(item["dataSources"]!.AsArray())!;
                Assert.Equal(dataSource, listedSource["id"]!.GetValue<Guid>());
                Assert.Equal(string.Empty, listedSource["name"]!.GetValue<string>());
            });
    }

    private async Task AddDataSourceReference(Guid homeId, Guid dataSourceId)
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.Set<DataSourceReference>().Add(new DataSourceReference { HomeId = homeId, DataSourceId = dataSourceId });
        await context.SaveChangesAsync();
    }
}
