using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Common;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Operations;

[Trait("Collection", "EndTest")]
public class UpdateOperationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, _, _, operation) = await TestInitialize();
        var request = new JsonObject { ["name"] = "New name" };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task StrangerCanNotUpdateOperation()
    {
        // Arrange
        var stranger = await AuthorizedAdmin();
        var (_, _, _, operation) = await TestInitialize();
        var request = new JsonObject { ["name"] = "New name" };

        // Act
        var response = await stranger.PatchAsync(OperationPath(operation), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task FriendWithManageCanUpdateOperation(string privilege)
    {
        // Arrange
        var (home, _, device, operation) = await TestInitialize();
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);
        var friend = await AuthorizedAdmin();
        var request = new JsonObject { ["name"] = "Friend name" };

        // Act
        var response = await friend.PatchAsync(OperationPath(operation), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task UserCanChangeNameOnly()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, _, operation) = await TestInitialize();
        var before = await GetOperation(client, operation);
        var request = new JsonObject { ["name"] = "Changed name" };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());
        var after = await GetOperation(client, operation);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("Changed name", after["name"]!.GetValue<string>());
        Assert.Equal(before["topic"]!.GetValue<string>(), after["topic"]!.GetValue<string>());
        Assert.Equal(before["type"]!.GetValue<string>(), after["type"]!.GetValue<string>());
        Assert.True(JsonNode.DeepEquals(before["configuration"], after["configuration"]));
    }

    [Fact]
    public async Task UserCanChangeJsonLocation()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, _, operation) = await TestInitialize();
        var request = new JsonObject
        {
            ["jsonNames"] = new JsonArray("state", "power"),
            ["saveOnUserAction"] = false,
            // Ignored: the type and meaning of the data cannot change.
            ["type"] = "Number",
        };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());
        var after = await GetOperation(client, operation);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("Boolean", after["type"]!.GetValue<string>());
        var configuration = after["configuration"]!;
        Assert.True(configuration["isJson"]!.GetValue<bool>());
        Assert.False(configuration["saveOnUserAction"]!.GetValue<bool>());
        Assert.Equal(["state", "power"], configuration["jsonNames"]!.AsArray().Select(x => x!.GetValue<string>()));
    }

    [Fact]
    public async Task InvalidJsonLocationIsRejected()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, _, operation) = await TestInitialize();
        var request = new JsonObject { ["jsonNames"] = new JsonArray() };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanRelinkToAnotherDataPointOfHome()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, broker, _, operation) = await TestInitialize();
        var oldReferenceId = await GetDataReferenceId(operation);
        var subscription = await Tests.PostSubscribtion(CreateUnauthorizedClient(), broker);
        var request = new JsonObject { ["dataSourceReferenceId"] = subscription };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(subscription, await GetLinkedSubscriptionId(operation));
        Assert.True(await DataReferenceExists(oldReferenceId!.Value));
    }

    [Fact]
    public async Task UserCanLinkByTopic()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, _, operation) = await TestInitialize();
        var topic = $"test/{Guid.NewGuid()}";
        var request = new JsonObject { ["topic"] = topic };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());
        var after = await GetOperation(client, operation);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(await SubscriptionExists(topic));
        Assert.Equal(topic, after["topic"]!.GetValue<string>());
    }

    [Fact]
    public async Task UnlinkedOperationCanBeLinkedAgain()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, broker, _, operation) = await TestInitialize();
        await UnlinkOperation(operation);
        var subscription = await Tests.PostSubscribtion(CreateUnauthorizedClient(), broker);
        var nameOnly = new JsonObject { ["name"] = "Unlinked name" };
        var link = new JsonObject { ["dataSourceReferenceId"] = subscription };

        // Act
        var nameResponse = await client.PatchAsync(OperationPath(operation), nameOnly.Serialize());
        var linkResponse = await client.PatchAsync(OperationPath(operation), link.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, nameResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, linkResponse.StatusCode);
        Assert.Equal(subscription, await GetLinkedSubscriptionId(operation));
    }

    [Fact]
    public async Task DataPointOfAnotherUserIsNotFound()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, _, operation) = await TestInitialize();
        var admin = await AuthorizedAdmin();
        var foreignBroker = await PostForeignBroker(admin);
        var foreignSubscription = await PostSubscription(admin, foreignBroker);
        var request = new JsonObject { ["dataSourceReferenceId"] = foreignSubscription };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DataPointUsedByAnotherDeviceIsConflict()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (home, _, _, operation) = await TestInitialize();
        var otherDevice = await PostDevice(home);
        var otherOperation = await PostBooleanOperation(otherDevice);
        var otherSubscription = await GetLinkedSubscriptionId(otherOperation);
        var request = new JsonObject { ["dataSourceReferenceId"] = otherSubscription };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("DataSourceReferenceAlreadyInUse", content);
    }

    [Fact]
    public async Task TopicAndDataPointTogetherAreRejected()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, broker, _, operation) = await TestInitialize();
        var subscription = await Tests.PostSubscribtion(CreateUnauthorizedClient(), broker);
        var request = new JsonObject
        {
            ["dataSourceReferenceId"] = subscription,
            ["topic"] = $"test/{Guid.NewGuid()}"
        };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static string OperationPath(Guid operationId) => $"{Paths.OperationsPath}/{operationId}";

    private async Task<(Guid Home, Guid Broker, Guid Device, Guid Operation)> TestInitialize()
    {
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        return (homeId, brokerId, deviceId, operationId);
    }

    private static async Task<JsonNode> GetOperation(HttpClient client, Guid operationId)
    {
        var response = await client.GetAsync(OperationPath(operationId));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
    }

    private static async Task<Guid> PostForeignBroker(HttpClient client)
    {
        var placeholder = Guid.NewGuid().ToString();
        var request = RequestFactory.CreatePostBrokerRequest(
            name: placeholder[..29],
            clientName: Guid.NewGuid().ToString(),
            url: placeholder,
            port: Random.Shared.Next(5000, 10000),
            protocolVersion: "MqttV5");

        var response = await client.PostAsync(Paths.BrokersPath, request.Serialize());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync())!.Id;
    }

    private static async Task<Guid> PostSubscription(HttpClient client, Guid brokerId)
    {
        var request = RequestFactory.CreatePostSubscribtionRequest($"test/{Guid.NewGuid()}");
        var response = await client.PostAsync(Paths.SubscribtionsPath(brokerId), request.Serialize());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync())!.Id;
    }

    private async Task<Guid?> GetDataReferenceId(Guid operationId)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        return await context.Operations
            .Where(x => x.Id == operationId)
            .Select(x => x.DataReferenceId)
            .FirstAsync();
    }

    private async Task<Guid?> GetLinkedSubscriptionId(Guid operationId)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        return await context.Operations
            .Where(x => x.Id == operationId)
            .Select(x => x.DataReference == null ? (Guid?)null : x.DataReference.DataSourceDataReferenceId)
            .FirstAsync();
    }

    private async Task<bool> DataReferenceExists(Guid dataReferenceId)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        return await context.DataReferences.AnyAsync(x => x.Id == dataReferenceId);
    }

    private async Task UnlinkOperation(Guid operationId)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        await context.Operations
            .Where(x => x.Id == operationId)
            .ExecuteUpdateAsync(x => x.SetProperty(o => o.DataReferenceId, (Guid?)null));
    }
}
