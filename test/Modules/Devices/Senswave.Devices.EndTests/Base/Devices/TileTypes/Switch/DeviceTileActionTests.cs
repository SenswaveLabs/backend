using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Devices.TileTypes.Switch;

[Trait("Collection", "EndTest")]
public class DeviceTileActionTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        var tileAction = RequestFactory.CreateActionRequest(value: false).Serialize();

        // Act
        var response = await client.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ActionFailsIfNoWorkingBroker()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        var tileAction = RequestFactory.CreateActionRequest(value: false).Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IfNotOwnerCanNotInvokeAction()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        var tileAction = RequestFactory.CreateActionRequest(value: false).Serialize();

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task TileActionAllowedWithDefaultPresence()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        var tileAction = RequestFactory.CreateActionRequest(value: false).Serialize();

        // Act — presence check passes, fails at broker
        var response = await client.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task TileActionPresenceGatesAccess()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var tileOperationId = await PostBooleanOperation(deviceId);
        var presenceOperationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, tileOperationId);
        await PatchDeviceWithBooleanPresence(deviceId, presenceOperationId);

        var tileAction = RequestFactory.CreateActionRequest(value: false).Serialize();

        // Act 1 — no presence values yet → 409
        var response1 = await client.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Set presence operation value to true
        await SetPresenceOperationValue(presenceOperationId, true);

        // Act 2 — presence = true → passes presence check, fails at broker → 400
        var response2 = await client.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Set presence operation value to false (newer timestamp)
        await SetPresenceOperationValue(presenceOperationId, false, DateTime.UtcNow.AddSeconds(1));

        // Act 3 — presence = false → 409
        var response3 = await client.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, response3.StatusCode);
    }

    [Fact]
    public async Task HomeDisplayRole_CanInvokeAction_PassesCanActLayer()
    {
        // Arrange
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        await PrepareHomeSharingForAdmin(home, "Display");

        var adminClient = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(adminClient);
        var tileAction = RequestFactory.CreateActionRequest(value: true).Serialize();

        // Act — passes CanAct authorization (fails later at broker connection -> 400 Bad Request)
        var response = await adminClient.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task HomeManageRole_CanInvokeAction_PassesCanActLayer()
    {
        // Arrange
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        await PrepareHomeSharingForAdmin(home, "Manage");

        var adminClient = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(adminClient);
        var tileAction = RequestFactory.CreateActionRequest(value: true).Serialize();

        // Act — passes CanAct authorization
        var response = await adminClient.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DeviceSharingDisplayOverride_BlocksActionEvenIfHomeIsManage()
    {
        // Arrange
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        await PrepareHomeSharingForAdmin(home, "Manage");
        await PrepareDeviceSharing("Display", deviceId);

        var adminClient = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(adminClient);
        var tileAction = RequestFactory.CreateActionRequest(value: true).Serialize();

        // Act — CanAct fails due to Display override -> 404 NotFound
        var response = await adminClient.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeviceSharingActionOverride_AllowsAction()
    {
        // Arrange
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        await PrepareHomeSharingForAdmin(home, "Display");
        await PrepareDeviceSharing("Action", deviceId);

        var adminClient = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(adminClient);
        var tileAction = RequestFactory.CreateActionRequest(value: true).Serialize();

        // Act — CanAct passes
        var response = await adminClient.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DeviceSharingManageOverride_AllowsAction()
    {
        // Arrange
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        await PrepareHomeSharingForAdmin(home, "Display");
        await PrepareDeviceSharing("Manage", deviceId);

        var adminClient = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(adminClient);
        var tileAction = RequestFactory.CreateActionRequest(value: true).Serialize();

        // Act — CanAct passes
        var response = await adminClient.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task NonSwitchTile_CannotInvokeAction_ReturnsBadRequest()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);

        // Display tile device
        var displayDevice = await PostDevice(home);
        var displayOp = await PostNumberOperation(displayDevice);
        await PatchDeviceWithDisplayTile(displayDevice, displayOp);

        // Default tile device
        var defaultDevice = await PostDevice(home);

        var tileAction = RequestFactory.CreateActionRequest(value: true).Serialize();

        // Act 1: Display tile cannot be acted upon
        var displayResponse = await client.PostAsync($"{Paths.DevicesPath}/{displayDevice}/tile/action", tileAction);

        // Act 2: Default tile cannot be acted upon
        var defaultResponse = await client.PostAsync($"{Paths.DevicesPath}/{defaultDevice}/tile/action", tileAction);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, displayResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, defaultResponse.StatusCode);
    }

    [Fact]
    public async Task ActionAuthorization_MatchesDisplayV2CanActFlag()
    {
        // Arrange
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        // Create devices
        var regularDevice = await PostDevice(home);
        var regularOp = await PostBooleanOperation(regularDevice);
        await PatchDeviceWithSwitchTile(regularDevice, regularOp);

        var displayOverrideDevice = await PostDevice(home);
        var displayOp = await PostBooleanOperation(displayOverrideDevice);
        await PatchDeviceWithSwitchTile(displayOverrideDevice, displayOp);

        var actionOverrideDevice = await PostDevice(home);
        var actionOp = await PostBooleanOperation(actionOverrideDevice);
        await PatchDeviceWithSwitchTile(actionOverrideDevice, actionOp);

        var manageOverrideDevice = await PostDevice(home);
        var manageOp = await PostBooleanOperation(manageOverrideDevice);
        await PatchDeviceWithSwitchTile(manageOverrideDevice, manageOp);

        // Share Home as Display with Admin
        await PrepareHomeSharingForAdmin(home, "Display");

        // Set device-level overrides
        await PrepareDeviceSharing("Display", displayOverrideDevice);
        await PrepareDeviceSharing("Action", actionOverrideDevice);
        await PrepareDeviceSharing("Manage", manageOverrideDevice);

        var adminClient = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(adminClient);

        // 1. Fetch GET /api/v2/devices/display to get canAct flags
        var displayResponse = await adminClient.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page=1&size=24");
        Assert.Equal(HttpStatusCode.OK, displayResponse.StatusCode);
        var displayJson = System.Text.Json.Nodes.JsonNode.Parse(await displayResponse.Content.ReadAsStringAsync())!;
        var items = displayJson["items"]!.AsArray();
        var itemMap = items.ToDictionary(x => x!["id"]!.GetValue<Guid>(), x => x!["permissions"]!["acts"]!.GetValue<bool>());

        var actionPayload = RequestFactory.CreateActionRequest(value: true).Serialize();

        // 2. Test each device against action endpoint:
        // If canAct == true, action endpoint must pass CanAct layer (returns 400 Bad Request because no live broker)
        // If canAct == false, action endpoint must reject with 404 NotFound (not revealing existence)

        foreach (var (deviceId, canAct) in itemMap)
        {
            var actionResponse = await adminClient.PostAsync($"{Paths.DevicesPath}/{deviceId}/tile/action", actionPayload);

            if (canAct)
            {
                Assert.Equal(HttpStatusCode.BadRequest, actionResponse.StatusCode);
            }
            else
            {
                Assert.Equal(HttpStatusCode.NotFound, actionResponse.StatusCode);
            }
        }
    }
}
