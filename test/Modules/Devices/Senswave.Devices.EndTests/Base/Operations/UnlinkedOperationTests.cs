using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Operations;

[Trait("Collection", "EndTest")]
public class UnlinkedOperationTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private static readonly TimeSpan UnlinkTimeout = TimeSpan.FromSeconds(15);

    [Fact]
    public async Task DeletingSubscriptionUnlinksOperationAndKeepsItsData()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var widget = await PostButtonWidget(operation);
        await PatchDeviceWithSwitchTile(device, operation);
        await SetOperationValue(operation, true);
        var subscription = await GetSubscriptionId(operation);

        // Act
        var response = await client.DeleteAsync(Paths.SubscribtionPathV2(broker, subscription));
        await WaitUntilUnlinked(operation);
        var getOperation = await client.GetAsync($"{Paths.OperationsPath}/{operation}");
        var getWidget = await client.GetAsync($"{Paths.WidgetsPath}/{widget}");
        var widgetAction = await client.PostAsync($"{Paths.WidgetsPath}/{widget}/action",
            RequestFactory.CreateActionRequest(value: "").Serialize());
        var tileAction = await client.PostAsync($"{Paths.DevicesPath}/{device}/tile/action",
            RequestFactory.CreateActionRequest(value: false).Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getOperation.StatusCode);
        var operationJson = JsonNode.Parse(await getOperation.Content.ReadAsStringAsync())!;
        Assert.Equal(string.Empty, operationJson["topic"]!.GetValue<string>());
        Assert.Equal(HttpStatusCode.OK, getWidget.StatusCode);
        await AssertOperationNotLinked(widgetAction);
        await AssertOperationNotLinked(tileAction);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var entity = await context.Operations.AsNoTracking().FirstAsync(x => x.Id == operation);
        Assert.NotEmpty(entity.Values);
        Assert.False(await context.DataReferences.AnyAsync(x => x.DataSourceDataReferenceId == subscription));
    }

    [Fact]
    public async Task ReturnsNotFoundForMissingSubscription()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();

        // Act
        var response = await client.DeleteAsync(Paths.SubscribtionPathV2(broker, Guid.NewGuid()));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task AssertOperationNotLinked(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("OperationNotLinked", await response.Content.ReadAsStringAsync());
    }

    private async Task<Guid> GetSubscriptionId(Guid operationId)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var operation = await context.Operations
            .AsNoTracking()
            .Include(x => x.DataReference)
            .FirstAsync(x => x.Id == operationId);
        return operation.DataReference!.DataSourceDataReferenceId;
    }

    private async Task WaitUntilUnlinked(Guid operationId)
    {
        var deadline = DateTime.UtcNow + UnlinkTimeout;

        while (DateTime.UtcNow < deadline)
        {
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();

            if (await context.Operations.AnyAsync(x => x.Id == operationId && x.DataReferenceId == null))
                return;

            await Task.Delay(TimeSpan.FromMilliseconds(200));
        }

        Assert.Fail("The operation was not unlinked in time.");
    }
}
