using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.DataSources;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.DataSources.Subscribtions;

[Trait("Collection", "EndTest")]
public class DeleteSubscribtionFailedUnlinkTests(FailingUnlinkEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<FailingUnlinkEnvironment>
{
    [Fact]
    public async Task SubscribtionStaysWhenOperationsCanNotBeUnlinked()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var operation = await PostBooleanOperation(await PostDevice(home));

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var dataPoint = context.Operations
            .Where(x => x.Id == operation)
            .Select(x => x.DataPointId);
        var subscriptionId = (await dataPoint.SingleAsync())!.Value;

        // Act
        var response = await client.DeleteAsync(Paths.SubscribtionPath(broker, subscriptionId));

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var codes = body["errors"]!.AsArray().Select(error => error!["code"]!.GetValue<string>());
        Assert.Equal([FailingUnlinkEnvironment.ErrorCode], codes);

        var listContent = await (await client.GetAsync(Paths.SubscribtionsPath(broker))).Content.ReadAsStringAsync();
        var subscriptions = JsonSerializer.Deserialize<SubscribtionsDto>(listContent)!;
        Assert.Contains(subscriptions.Items, x => x.Id == subscriptionId);

        Assert.Equal(subscriptionId, await dataPoint.SingleAsync());
    }
}
