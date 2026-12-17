using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.DataSources.EndTests.Base.Brokers;

[Trait("Collection", "EndTest")]
public class DeleteBrokerV2Tests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private static readonly TimeSpan CleanupTimeout = TimeSpan.FromSeconds(15);

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPathV2}/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task DeletesUsedBrokerWithSubscriptionsDetachesHomeAndUnlinksOperation()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPathV2}/{broker}");
        var getResponse = await client.GetAsync($"{Paths.BrokersPath}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

        using (var scope = Factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
            Assert.False(await context.Subscribtions.AnyAsync(x => x.BrokerId == broker));
        }

        await WaitUntil(async scope => !await scope.ServiceProvider.GetRequiredService<HomesContext>()
            .DataSourceReferences.AnyAsync(x => x.HomeId == home), "The home was not detached in time.");

        await WaitUntil(async scope => await scope.ServiceProvider.GetRequiredService<DevicesContext>()
            .Operations.AnyAsync(x => x.Id == operation && x.DataReferenceId == null), "The operation was not unlinked in time.");
    }

    [Fact]
    public async Task ReturnsNotFoundForBrokerOfAnotherUser()
    {
        // Arrange
        var broker = await PostBroker();
        var intruder = await AuthorizedIntruder();

        // Act
        var response = await intruder.DeleteAsync($"{Paths.BrokersPathV2}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task WaitUntil(Func<IServiceScope, Task<bool>> condition, string message)
    {
        var deadline = DateTime.UtcNow + CleanupTimeout;

        while (DateTime.UtcNow < deadline)
        {
            using var scope = Factory.Services.CreateScope();

            if (await condition(scope))
                return;

            await Task.Delay(TimeSpan.FromMilliseconds(200));
        }

        Assert.Fail(message);
    }
}
