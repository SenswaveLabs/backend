using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Common;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Widgets;

[Trait("Collection", "EndTest")]
public class GetWidgetTypesForOperationTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private static readonly string[] AllWidgetTypes =
        ["Button", "Switch", "Radio", "Slider", "Color", "TimeSeriesGraph", "Display"];

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, _, operation) = await Arrange(PostBooleanOperation);

        // Act
        var response = await client.GetAsync(WidgetTypesPath(operation));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task NotExistingOperationReturnsNotFound()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync(WidgetTypesPath(Guid.NewGuid()));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MaliciousCanNotGetWidgetTypes()
    {
        // Arrange
        var malicious = CreateUnauthorizedClient();
        var (_, _, operation) = await Arrange(PostBooleanOperation);

        // Act
        await AuthorizeClientAsAdmin(malicious);
        var response = await malicious.GetAsync(WidgetTypesPath(operation));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(DisplayDevicePrivileges))]
    public async Task FriendCanGetWidgetTypes(string privilege)
    {
        // Arrange
        var friend = CreateUnauthorizedClient();
        var (home, device, operation) = await Arrange(PostBooleanOperation);
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.GetAsync(WidgetTypesPath(operation));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task BooleanOperation()
    {
        // Arrange
        var (_, _, operation) = await Arrange(PostBooleanOperation);

        // Act
        var json = await GetWidgetTypes(operation);

        // Assert
        AssertAvailable(json, operation, "Button", "Switch");
        AssertUnavailableBecause(json, "OperationTypeNotSupported", "Radio", "Slider", "Color", "TimeSeriesGraph", "Display");
    }

    [Fact]
    public async Task IntegerOperationWithoutRange()
    {
        // Arrange
        var (_, _, operation) = await Arrange(PostIntegerOperation);

        // Act
        var json = await GetWidgetTypes(operation);

        // Assert
        AssertAvailable(json, operation, "Button", "TimeSeriesGraph", "Display");
        AssertUnavailableBecause(json, "InvalidCharacteristicRange", "Slider");
        AssertUnavailableBecause(json, "OperationTypeNotSupported", "Switch", "Radio", "Color");
    }

    [Fact]
    public async Task IntegerOperationWithRange()
    {
        // Arrange
        var (_, _, operation) = await Arrange(PostIntegerRangedOperation);

        // Act
        var json = await GetWidgetTypes(operation);

        // Assert
        AssertAvailable(json, operation, "Button", "Slider", "TimeSeriesGraph", "Display");
        AssertUnavailableBecause(json, "OperationTypeNotSupported", "Switch", "Radio", "Color");
    }

    [Fact]
    public async Task IntegerOperationWithTooNarrowRange()
    {
        // Arrange
        var (_, _, operation) = await Arrange(device => PostIntegerOperationWithRange(device, min: 0, max: 1));

        // Act
        var json = await GetWidgetTypes(operation);

        // Assert
        AssertAvailable(json, operation, "Button", "TimeSeriesGraph", "Display");
        AssertUnavailableBecause(json, "CharacteristicRangeTooNarrow", "Slider");
    }

    [Fact]
    public async Task NumberOperationWithoutRange()
    {
        // Arrange
        var (_, _, operation) = await Arrange(PostNumberOperation);

        // Act
        var json = await GetWidgetTypes(operation);

        // Assert
        AssertAvailable(json, operation, "Button", "TimeSeriesGraph", "Display");
        AssertUnavailableBecause(json, "InvalidCharacteristicRange", "Slider");
        AssertUnavailableBecause(json, "OperationTypeNotSupported", "Switch", "Radio", "Color");
    }

    [Fact]
    public async Task NumberOperationWithRange()
    {
        // Arrange
        var (_, _, operation) = await Arrange(PostNumberRangedOperation);

        // Act
        var json = await GetWidgetTypes(operation);

        // Assert
        AssertAvailable(json, operation, "Button", "Slider", "TimeSeriesGraph", "Display");
        AssertUnavailableBecause(json, "OperationTypeNotSupported", "Switch", "Radio", "Color");
    }

    [Fact]
    public async Task OptionsOperation()
    {
        // Arrange
        var (_, _, operation) = await Arrange(PostOptionsOperation);

        // Act
        var json = await GetWidgetTypes(operation);

        // Assert
        AssertAvailable(json, operation, "Button", "Radio");
        AssertUnavailableBecause(json, "OperationTypeNotSupported", "Switch", "Slider", "Color", "TimeSeriesGraph", "Display");
    }

    [Fact]
    public async Task HexColorOperation()
    {
        // Arrange
        var (_, _, operation) = await Arrange(PostHexColorOperation);

        // Act
        var json = await GetWidgetTypes(operation);

        // Assert
        AssertAvailable(json, operation, "Button", "Color");
        AssertUnavailableBecause(json, "OperationTypeNotSupported", "Switch", "Radio", "Slider", "TimeSeriesGraph", "Display");
    }

    [Fact]
    public async Task TextOperation()
    {
        // Arrange
        var (_, _, operation) = await Arrange(PostTextOperation);

        // Act
        var json = await GetWidgetTypes(operation);

        // Assert
        AssertAvailable(json, operation, "Button", "Display");
        AssertUnavailableBecause(json, "OperationTypeNotSupported", "Switch", "Radio", "Slider", "Color", "TimeSeriesGraph");
    }

    [Fact]
    public async Task AvailableSliderCanBeCreated()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, _, operation) = await Arrange(PostIntegerRangedOperation);
        var json = await GetWidgetTypes(operation);
        var request = RequestFactory.CreatePostWidget(
            operationId: operation,
            type: "Slider",
            name: Guid.NewGuid().ToString(),
            config: new() { ["step"] = 1 });

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());

        // Assert
        Assert.Contains("Slider", AvailableTypes(json));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    #region Helpers

    private static string WidgetTypesPath(Guid operationId) => $"{Paths.WidgetsPath}/types?operationId={operationId}";

    private async Task<(Guid, Guid, Guid)> Arrange(Func<Guid, Task<Guid>> postOperation)
    {
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await postOperation(device);

        return (home, device, operation);
    }

    private async Task<JsonObject> GetWidgetTypes(Guid operationId)
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var response = await client.GetAsync(WidgetTypesPath(operationId));
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonNode.Parse(content)!.AsObject();
    }

    private async Task<Guid> PostIntegerOperationWithRange(Guid deviceId, int min, int max)
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var request = RequestFactory.CreatePostOperation(
            deviceId: deviceId,
            name: Guid.NewGuid().ToString()[..29],
            type: "Integer",
            configuration: new JsonObject
            {
                ["min"] = min,
                ["max"] = max,
                ["jsonNames"] = new JsonArray("value"),
                ["isJson"] = true
            },
            topic: Guid.NewGuid().ToString());

        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return JsonSerializer.Deserialize<IdResponse>(content)!.Id;
    }

    private static List<string> AvailableTypes(JsonObject json) => json["available"]!.AsArray()
        .Select(x => x!["type"]!.GetValue<string>())
        .ToList();

    private static void AssertAvailable(JsonObject json, Guid operationId, params string[] expected)
    {
        Assert.Equal(operationId, json["operationId"]!.GetValue<Guid>());
        Assert.Equal(expected.Order(), AvailableTypes(json).Order());

        var unavailable = json["unavailable"]!.AsArray()
            .Select(x => x!["type"]!.GetValue<string>());

        Assert.Equal(AllWidgetTypes.Order(), AvailableTypes(json).Concat(unavailable).Order());
    }

    private static void AssertUnavailableBecause(JsonObject json, string reasonCode, params string[] widgetTypes)
    {
        var unavailable = json["unavailable"]!.AsArray();

        foreach (var widgetType in widgetTypes)
        {
            var entry = unavailable.SingleOrDefault(x => x!["type"]!.GetValue<string>() == widgetType);

            Assert.NotNull(entry);

            var reasons = entry!["unavailabilityReasons"]!.AsArray();
            Assert.Contains(reasons, reason => reason!["code"]!.GetValue<string>() == reasonCode);
            Assert.All(reasons, reason => Assert.False(string.IsNullOrWhiteSpace(reason!["description"]!.GetValue<string>())));
        }
    }

    #endregion
}
