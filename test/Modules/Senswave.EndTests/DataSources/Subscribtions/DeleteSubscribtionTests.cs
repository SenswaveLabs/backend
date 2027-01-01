using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.DataSources;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.DataSources.Subscribtions;

[Trait("Collection", "EndTest")]
public class DeleteSubscribtionTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var subscriptionId = await PrepareSubscribtion(broker);

        // Act
        var response = await client.DeleteAsync(Paths.SubscribtionPath(broker, subscriptionId));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanDeleteSubscribtion()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var subscriptionId = await PrepareSubscribtion(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync(Paths.SubscribtionPath(broker, subscriptionId));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task NotOwnerCannotDeleteSubscribtion()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var subscriptionId = await PrepareSubscribtion(broker);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.DeleteAsync(Paths.SubscribtionPath(broker, subscriptionId));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeletedSubscribtionIsRemovedFromList()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var topic = $"test/{Guid.NewGuid()}";
        var subscriptionId = await PrepareSubscribtion(broker, topic);

        await AuthorizeClientAsUser(client);

        // Act
        var deleteResponse = await client.DeleteAsync(Paths.SubscribtionPath(broker, subscriptionId));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var listResponse = await client.GetAsync(Paths.SubscribtionsPath(broker));
        var listContent = await listResponse.Content.ReadAsStringAsync();
        var subscriptions = JsonSerializer.Deserialize<SubscribtionsDto>(listContent) ?? new();

        Assert.DoesNotContain(subscriptions.Items, x => x.Id == subscriptionId);
    }

    [Fact]
    public async Task DeleteOneSubscribtionLeavesOthersIntact()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var topicToDelete = $"test/{Guid.NewGuid()}";
        var topicToKeep = $"test/{Guid.NewGuid()}";
        var subscriptionToDelete = await PrepareSubscribtion(broker, topicToDelete);
        var subscriptionToKeep = await PrepareSubscribtion(broker, topicToKeep);

        await AuthorizeClientAsUser(client);

        // Act
        var deleteResponse = await client.DeleteAsync(Paths.SubscribtionPath(broker, subscriptionToDelete));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var listResponse = await client.GetAsync(Paths.SubscribtionsPath(broker));
        var listContent = await listResponse.Content.ReadAsStringAsync();
        var subscriptions = JsonSerializer.Deserialize<SubscribtionsDto>(listContent) ?? new();

        Assert.DoesNotContain(subscriptions.Items, x => x.Id == subscriptionToDelete);
        Assert.Contains(subscriptions.Items, x => x.Topic == topicToKeep);
    }

    [Fact]
    public async Task DeletingUsedSubscribtionUnlinksItsOperation()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (broker, device) = await PrepareDeviceWithBroker();
        var operation = await PostBooleanOperation(device);
        var widget = await PostButtonWidget(operation);
        await SetOperationValue(operation, JsonValue.Create(true));
        var subscriptionId = await GetDataPointId(operation);

        // Act
        var response = await client.DeleteAsync(Paths.SubscribtionPath(broker, subscriptionId));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(string.Empty, (await GetOperation(client, Paths.OperationsPath, operation))["topic"]!.GetValue<string>());

        var data = await GetOperation(client, Paths.OperationsPathV2, operation);
        Assert.True(data.ContainsKey("dataPointId"));
        Assert.Null(data["dataPointId"]);

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        Assert.Equal(1, await context.OperationValues.CountAsync(x => x.OperationId == operation));
        Assert.True(await context.Widgets.AnyAsync(x => x.Id == widget));
    }

    [Fact]
    public async Task DeletingSubscribtionKeepsOtherOperationsLinked()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (broker, device) = await PrepareDeviceWithBroker();
        var unlinked = await PostBooleanOperation(device);
        var linked = await PostBooleanOperation(device);
        var subscriptionId = await GetDataPointId(unlinked);
        var otherSubscriptionId = await GetDataPointId(linked);

        // Act
        var response = await client.DeleteAsync(Paths.SubscribtionPath(broker, subscriptionId));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var data = await GetOperation(client, Paths.OperationsPathV2, linked);
        Assert.Equal(otherSubscriptionId, data["dataPointId"]!.GetValue<Guid>());
    }

    [Fact]
    public async Task DeleteNonExistentSubscribtionReturnsNotFound()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var nonExistentSubscriptionId = Guid.NewGuid();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync(Paths.SubscribtionPath(broker, nonExistentSubscriptionId));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteSubscribtionFromNonExistentBrokerReturnsNotFound()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var nonExistentBrokerId = Guid.NewGuid();
        var subscriptionId = Guid.NewGuid();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync(Paths.SubscribtionPath(nonExistentBrokerId, subscriptionId));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<(Guid Broker, Guid Device)> PrepareDeviceWithBroker()
    {
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        return (broker, await PostDevice(home));
    }

    private async Task<Guid> GetDataPointId(Guid operationId)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        return await context.Operations
            .Where(x => x.Id == operationId)
            .Select(x => x.DataPointId!.Value)
            .FirstAsync();
    }

    private static async Task<JsonObject> GetOperation(HttpClient client, string path, Guid operationId)
    {
        var response = await client.GetAsync($"{path}/{operationId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync())!.AsObject();
    }
}
