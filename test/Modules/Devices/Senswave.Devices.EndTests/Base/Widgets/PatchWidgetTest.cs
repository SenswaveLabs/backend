using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.EndTests.Models;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Widgets;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PatchWidgetTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    //TODO: Fix
    //[Fact]
    //public async Task ShouldBeSecuredEndpoint()
    //{
    //    // Arrange
    //    var user = CreateClient();

    //    var entitiesMap = await BaseArrange();

    //    var request = CreateRequest(entitiesMap["dashboard"], entitiesMap["operation"]);

    //    // Act
    //    var response = await user.PatchAsync($"{Paths.WidgetsPath}/{entitiesMap["widget"]}", request.Serialize());

    //    // Assert
    //    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    //}

    //[Fact]
    //public async Task UserCanPatchWidget()
    //{
    //    // Arrange
    //    var user = CreateClient();
    //    await AuthorizeClientAsUser(user);

    //    var entitiesMap = await BaseArrange();

    //    var request = CreateRequest(entitiesMap["dashboard"], entitiesMap["operation"]);

    //    // Act
    //    var response = await user.PatchAsync($"{Paths.WidgetsPath}/{entitiesMap["widget"]}", request.Serialize());

    //    // Assert
    //    Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    //}

    //[Fact]
    //public async Task NameIsValidated()
    //{
    //    // Arrange
    //    var user = CreateClient();
    //    var entitiesMap = await BaseArrange();
    //    var tooLongNameRequest = CreateRequest(entitiesMap["dashboard"], entitiesMap["operation"]);
    //    tooLongNameRequest.Name = $"{Guid.NewGuid()}{Guid.NewGuid()}{Guid.NewGuid()}{Guid.NewGuid()}";

    //    // Act
    //    await AuthorizeClientAsUser(user);
    //    var wrongResponse1 = await user.PatchAsync($"{Paths.WidgetsPath}/{entitiesMap["widget"]}", tooLongNameRequest.Serialize());

    //    // Assert
    //    Assert.Equal(HttpStatusCode.BadRequest, wrongResponse1.StatusCode);
    //}

    //[Fact]
    //public async Task WidgetConfigurationValidationIsWorking()
    //{
    //    // Arrange
    //    var user = CreateClient();
    //    var entitiesMap = await BaseArrange();

    //    var wrongSwitchConf = CreateRequest(entitiesMap["dashboard"], entitiesMap["operation"]);
    //    wrongSwitchConf.WidgetConfiguration = "{\"onVale\": \"on\",\"offValue\": \"off\"sdfg}";
    //    // Act
    //    await AuthorizeClientAsUser(user);
    //    var wrongResponse2 = await user.PatchAsync($"{Paths.WidgetsPath}/{entitiesMap["widget"]}", wrongSwitchConf.Serialize());

    //    // Assert
    //    Assert.Equal(HttpStatusCode.BadRequest, wrongResponse2.StatusCode);
    //}

    //[Fact]
    //public async Task CannotChangeOperationToNotDeviceOperation()
    //{
    //    // Arrange
    //    var user = CreateClient();
    //    await AuthorizeClientAsUser(user);

    //    var entitiesMap = await BaseArrange();
    //    var differentEntitiesMap = await BaseArrange();

    //    var request = CreateRequest(entitiesMap["dashboard"], differentEntitiesMap["operation"]);

    //    // Act
    //    var response = await user.PatchAsync($"{Paths.WidgetsPath}/{entitiesMap["widget"]}", request.Serialize());

    //    // Assert
    //    Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    //}

    //[Fact]
    //public async Task NewWidgetCollideWithOthers()
    //{
    //    // Arrange
    //    var user = CreateClient();
    //    await AuthorizeClientAsUser(user);

    //    var entitiesMap = await BaseArrange();
    //    await PostSwitchWidget(entitiesMap["operation"], entitiesMap["dashboard"], 2);

    //    var request = CreateRequest(entitiesMap["dashboard"], entitiesMap["operation"]);
    //    request.Position.X = 2; // pre-created widget will collide with secondWidget

    //    // Act
    //    var response = await user.PatchAsync($"{Paths.WidgetsPath}/{entitiesMap["widget"]}", request.Serialize());

    //    // Assert
    //    Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    //}

    //[Theory]
    //[MemberData(nameof(ManageDevicePrivileges))]
    //public async Task UserWithProperPrivilegeCanPatchWidget(string privilege)
    //{
    //    // Arrange
    //    var friend = CreateClient();
    //    await AuthorizeClientAsAdmin(friend);

    //    var entitiesMap = await BaseArrange();

    //    var request = CreateRequest(entitiesMap["dashboard"], entitiesMap["operation"]);
    //    await PrepareHomeSharingForAdmin(entitiesMap["home"]);
    //    await PrepareDeviceSharing(privilege, entitiesMap["device"]);

    //    // Act
    //    var response = await friend.PatchAsync($"{Paths.WidgetsPath}/{entitiesMap["widget"]}", request.Serialize());

    //    // Assert
    //    Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    //}

    //[Theory]
    //[MemberData(nameof(NotManageDevicePrivileges))]
    //public async Task UserWithNonProperPrivilegeCanNotPatchWidget(string privilege)
    //{
    //    // Arrange
    //    var friend = CreateClient();
    //    await AuthorizeClientAsAdmin(friend);

    //    var entitiesMap = await BaseArrange();

    //    var request = CreateRequest(entitiesMap["dashboard"], entitiesMap["operation"]);
    //    await PrepareHomeSharingForAdmin(entitiesMap["home"]);
    //    await PrepareDeviceSharing(privilege, entitiesMap["device"]);

    //    // Act
    //    var response = await friend.PatchAsync($"{Paths.WidgetsPath}/{entitiesMap["widget"]}", request.Serialize());

    //    // Assert
    //    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    //}

    //private async Task<IDictionary<string, Guid>> BaseArrange(int widgetX = 0)
    //{
    //    /* Create:
    //         * home with default broker
    //         * device
    //         * operation (base on this device)
    //         * dashboard (base on this device)
    //         * widget (base on operation and dashboard)
    //     All entities are saved in database
    //     Return the dictionary with all Guid's
    //     */
    //    var home = await CreateHomeWithBroker();

    //    var device = await PostDevice(home);
    //    var dashboard = await PostDashboard(device);
    //    var operation = await PostBooleanOperation(device);

    //    var widget = await PostSwitchWidget(operation, dashboard, widgetX);

    //    return new Dictionary<string, Guid>
    //    {
    //        { "home", home },
    //        { "device", device },
    //        { "dashboard", dashboard },
    //        { "widget", widget },
    //        { "operation", operation}
    //    };

    //}
    //private async Task<Guid> CreateHomeWithBroker()
    //{
    //    var home = await PostHome();
    //    var broker = await PostBroker();

    //    await PutBrokerForHome(broker, home);
    //    return home;
    //}

    //private static PatchWidgetTestDto CreateRequest(Guid dashboardId, Guid operationId) => new()
    //{
    //    DashboardId = dashboardId,
    //    OperationId = operationId,

    //    Icon = "default",
    //    Name = "Widget" + Guid.NewGuid(),

    //    WidgetType = "Button",
    //    WidgetConfiguration = "{\"value\": \"true\"}",

    //    Position = new PositionTestDto
    //    {
    //        X = 0,
    //        Y = 0,
    //        Height = 1,
    //        Width = 1
    //    }
    //};
}