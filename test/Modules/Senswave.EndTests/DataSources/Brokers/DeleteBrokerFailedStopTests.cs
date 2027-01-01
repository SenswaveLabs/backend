using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.DataSources.Brokers;

[Trait("Collection", "EndTest")]
public class DeleteBrokerFailedStopTests(MockedClientProxyEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<MockedClientProxyEnvironment>
{
    [Fact]
    public async Task DeleteChangesNothingWhenClientCanNotBeStopped()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var operation = await PostBooleanOperation(await PostDevice(home));
        var dataPoint = await GetDataPointId(operation);
        factory.Proxy
            .Setup(x => x.ClientExists(broker, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        factory.Proxy
            .Setup(x => x.Stop(broker, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Guid>.Failure([]));

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var codes = body["errors"]!.AsArray().Select(error => error!["code"]!.GetValue<string>());
        Assert.Equal(["FailedToStopClient"], codes);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Paths.BrokersPath}/{broker}")).StatusCode);
        var homeBody = JsonNode.Parse(await client.GetStringAsync($"{Paths.HomesPath}/{home}"))!;
        Assert.Equal(broker, homeBody["dataSource"]!["id"]!.GetValue<Guid>());
        Assert.NotNull(dataPoint);
        Assert.Equal(dataPoint, await GetDataPointId(operation));
    }

    private async Task<Guid?> GetDataPointId(Guid operationId)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        return await context.Operations
            .Where(x => x.Id == operationId)
            .Select(x => x.DataPointId)
            .SingleAsync();
    }
}
