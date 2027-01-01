using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.DataSources.Brokers;

[Trait("Collection", "EndTest")]
public class DeleteBrokerFailedUnlinkTests(FailingUnlinkEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<FailingUnlinkEnvironment>
{
    [Fact]
    public async Task BrokerStaysWhenOperationsCanNotBeUnlinked()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        await PostBooleanOperation(await PostDevice(home));

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var codes = body["errors"]!.AsArray().Select(error => error!["code"]!.GetValue<string>());
        Assert.Equal([FailingUnlinkEnvironment.ErrorCode], codes);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Paths.BrokersPath}/{broker}")).StatusCode);

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        Assert.True(await context.DataSourceReferences.AnyAsync(x => x.HomeId == home && x.DataSourceId == broker));
    }

    [Fact]
    public async Task SecondDeleteFinishesTheWorkAfterUnlinkingFailed()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        var subscribtion = await PrepareSubscribtion(broker);
        factory.Repository
            .SetupSequence(x => x.Unlink(
                It.Is<IReadOnlyCollection<Guid>>(ids => ids.Contains(subscribtion)), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<UnlinkedOperation>>.Failure(
                Error.ServerError(FailingUnlinkEnvironment.ErrorCode, "Operations can not be unlinked.")))
            .ReturnsAsync(Result<List<UnlinkedOperation>>.Success([]));

        // Act
        var firstResponse = await client.DeleteAsync($"{Paths.BrokersPath}/{broker}");
        var secondResponse = await client.DeleteAsync($"{Paths.BrokersPath}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, secondResponse.StatusCode);

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
        Assert.False(await context.Brokers.AnyAsync(x => x.Id == broker));
    }
}
