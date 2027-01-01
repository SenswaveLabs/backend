using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Common;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Operations;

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
        var subscription = await Tests.PostSubscribtion(CreateUnauthorizedClient(), broker);
        var request = new JsonObject { ["dataPointId"] = subscription };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(subscription, await GetDataPointId(operation));
    }

    [Fact]
    public async Task ReleasedDataPointCanBeUsedByAnotherDevice()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (home, broker, _, operation) = await TestInitialize();
        var released = await GetDataPointId(operation);
        var otherOperation = await PostBooleanOperation(await PostDevice(home));
        var subscription = await Tests.PostSubscribtion(CreateUnauthorizedClient(), broker);
        var release = new JsonObject { ["dataPointId"] = subscription };
        var take = new JsonObject { ["dataPointId"] = released };

        // Act
        var releaseResponse = await client.PatchAsync(OperationPath(operation), release.Serialize());
        var takeResponse = await client.PatchAsync(OperationPath(otherOperation), take.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, releaseResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, takeResponse.StatusCode);
        Assert.Equal(released, await GetDataPointId(otherOperation));
    }

    [Fact]
    public async Task LeftoverDataPointCanBeTakenOver()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (home, broker, device, operation) = await TestInitialize();
        var subscription = await Tests.PostSubscribtion(CreateUnauthorizedClient(), broker);
        await AddLeftoverDataPoint(await PostDevice(home), subscription);
        var request = new JsonObject { ["dataPointId"] = subscription };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(subscription, await GetDataPointId(operation));
        Assert.Equal(device, await GetDataPointDevice(subscription));
    }

    [Fact]
    public async Task DataPointStaysWhenAnotherOperationUsesIt()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, broker, device, operation) = await TestInitialize();
        var shared = await GetDataPointId(operation);
        var otherOperation = await PostBooleanOperation(device);
        var subscription = await Tests.PostSubscribtion(CreateUnauthorizedClient(), broker);
        var share = new JsonObject { ["dataPointId"] = shared };
        var leave = new JsonObject { ["dataPointId"] = subscription };

        // Act
        var shareResponse = await client.PatchAsync(OperationPath(otherOperation), share.Serialize());
        var leaveResponse = await client.PatchAsync(OperationPath(operation), leave.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, shareResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, leaveResponse.StatusCode);
        Assert.Equal(subscription, await GetDataPointId(operation));
        Assert.Equal(shared, await GetDataPointId(otherOperation));
        Assert.Equal(device, await GetDataPointDevice(shared!.Value));
    }

    [Fact]
    public async Task TopicIsNotAcceptedAndNoSubscriptionIsCreated()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, _, operation) = await TestInitialize();
        var before = await GetOperation(client, operation);
        var linkedBefore = await GetDataPointId(operation);
        var topic = $"test/{Guid.NewGuid()}";
        var request = new JsonObject { ["topic"] = topic };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());
        var after = await GetOperation(client, operation);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(await SubscriptionExists(topic));
        Assert.Equal(before["topic"]!.GetValue<string>(), after["topic"]!.GetValue<string>());
        Assert.Equal(linkedBefore, await GetDataPointId(operation));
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
        var link = new JsonObject { ["dataPointId"] = subscription };

        // Act
        var nameResponse = await client.PatchAsync(OperationPath(operation), nameOnly.Serialize());
        var linkResponse = await client.PatchAsync(OperationPath(operation), link.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, nameResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, linkResponse.StatusCode);
        Assert.Equal(subscription, await GetDataPointId(operation));
    }

    [Fact]
    public async Task LinkingInHomeWithoutADataSourceIsNotFound()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        await RemoveDataSourceDirectly(home);
        var request = new JsonObject { ["dataPointId"] = Guid.NewGuid() };

        // Act
        var response = await client.PatchAsync($"{Paths.OperationsPath}/{operation}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("\"BrokerNotFound\"", await response.Content.ReadAsStringAsync());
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
        var request = new JsonObject { ["dataPointId"] = foreignSubscription };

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
        var otherSubscription = await GetDataPointId(otherOperation);
        var request = new JsonObject { ["dataPointId"] = otherSubscription };

        // Act
        var response = await client.PatchAsync(OperationPath(operation), request.Serialize());
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("DataSourceReferenceAlreadyInUse", content);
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

    private async Task<Guid?> GetDataPointId(Guid operationId)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        return await context.Operations
            .Where(x => x.Id == operationId)
            .Select(x => x.DataPointId)
            .FirstAsync();
    }

    private async Task<Guid> GetDataPointDevice(Guid dataPointId)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        return await context.DataPoints
            .Where(x => x.Id == dataPointId)
            .Select(x => x.DeviceId)
            .SingleAsync();
    }
}
