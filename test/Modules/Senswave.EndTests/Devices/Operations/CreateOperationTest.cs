using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.Common;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Operations;

[Trait("Collection", "EndTest")]
public class CreateOperationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var request = CreateBooleanOperationRequest(device);

        // Act
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidationIsWorking()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var emptyNameRequest = CreateBooleanOperationRequest(device);
        emptyNameRequest["name"] = "";

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, emptyNameRequest.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task TopicCanNotBeSharedBetweenDevices()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var duplicateDevice = await PostDevice(home);

        var request = CreateBooleanOperationRequest(device);
        var duplicateRequest = CreateBooleanOperationRequest(duplicateDevice);
        duplicateRequest["topic"] = request["topic"]!.GetValue<string>();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());
        var duplicateResponse = await client.PostAsync(Paths.OperationsPath, duplicateRequest.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task TopicCanNotBeSharedBetweenDevicesExecutedConcurrently()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var duplicateDevice = await PostDevice(home);

        var request = CreateBooleanOperationRequest(device);
        var duplicateRequest = CreateBooleanOperationRequest(duplicateDevice);
        duplicateRequest["topic"] = request["topic"]!.GetValue<string>();

        // Act
        await AuthorizeClientAsUser(client);

        var responseTask = client
            .PostAsync(Paths.OperationsPath, request.Serialize());

        var duplicateResponseTask = client
            .PostAsync(Paths.OperationsPath, duplicateRequest.Serialize());

        var responses = await Task.WhenAll(responseTask, duplicateResponseTask);

        // Assert
        Assert.Contains(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Contains(responses, r => r.StatusCode is HttpStatusCode.Conflict or HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task LeftoverDataPointCanBeTakenOver()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var otherDevice = await PostDevice(home);
        var request = CreateBooleanOperationRequest(device);
        var subscription = await PrepareSubscribtion(broker, request["topic"]!.GetValue<string>());
        await AddLeftoverDataPoint(otherDevice, subscription);

        // Act
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var scope = Services.CreateScope();
        var dataPoint = await scope.ServiceProvider.GetRequiredService<DevicesContext>().DataPoints
            .Include(x => x.Operations)
            .SingleAsync(x => x.Id == subscription);
        Assert.Equal(device, dataPoint.DeviceId);
        Assert.Single(dataPoint.Operations);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task FriendCanCreateOperation(string privilege)
    {
        // Arrange
        var friend = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var request = CreateBooleanOperationRequest(device);

        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(NotManageDevicePrivileges))]
    public async Task FriendCanNotCreateOperation(string privilege)
    {
        // Arrange
        var friend = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var request = CreateBooleanOperationRequest(device);

        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.False(await SubscriptionExists(request["topic"]!.GetValue<string>()));
    }

    [Fact]
    public async Task InvalidConfigurationDoesNotCreateSubscription()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var request = CreateBooleanOperationRequest(device);
        request["configuration"]!["trueValue"] = "same";
        request["configuration"]!["falseValue"] = "same";

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(await SubscriptionExists(request["topic"]!.GetValue<string>()));
    }

    [Fact]
    public async Task CreatedOperationCreatesSubscription()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var request = CreateBooleanOperationRequest(device);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(await SubscriptionExists(request["topic"]!.GetValue<string>()));
    }

    [Fact]
    public async Task DataPointOfCreatedOperationHasTheIdOfTheSubscription()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var request = CreateBooleanOperationRequest(device);
        var topic = request["topic"]!.GetValue<string>();

        // Act
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var operationId = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync())!.Id;

        using var scope = Services.CreateScope();
        var subscription = await scope.ServiceProvider.GetRequiredService<DataSourcesContext>().Subscribtions
            .SingleAsync(x => x.Topic == topic);
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var operation = await devicesContext.Operations.SingleAsync(x => x.Id == operationId);
        var dataPoint = await devicesContext.DataPoints.SingleAsync(x => x.DeviceId == device);

        Assert.Equal(subscription.Id, operation.DataPointId);
        Assert.Equal(subscription.Id, dataPoint.Id);
    }

    [Fact]
    public async Task HomeWithoutADataSourceIsNotFound()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHome();
        var device = await PostDevice(home);
        var request = CreateBooleanOperationRequest(device);

        // Act
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("\"BrokerNotFound\"", await response.Content.ReadAsStringAsync());
        Assert.False(await SubscriptionExists(request["topic"]!.GetValue<string>()));
    }

    [Fact]
    public async Task OperationCanBeCreatedAfterTheHomeGetsADataSource()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHome();
        var device = await PostDevice(home);
        await PostDashboard(device);
        await PutBrokerForHome(home);
        var request = CreateBooleanOperationRequest(device);

        // Act
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static JsonObject CreateBooleanOperationRequest(Guid deviceId) => new()
    {
        ["deviceId"] = deviceId,
        ["name"] = Guid.NewGuid().ToString(),
        ["type"] = "Boolean",
        ["configuration"] = new JsonObject()
        {
            ["jsonNames"] = new JsonArray("value"),
            ["isJson"] = true
        },
        ["topic"] = Guid.NewGuid().ToString()
    };
}
