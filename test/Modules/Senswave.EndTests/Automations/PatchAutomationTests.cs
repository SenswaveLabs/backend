using Newtonsoft.Json.Linq;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;


namespace Senswave.EndTests.Automations;

[Trait("Collection", "EndTest")]
public class PatchAutomationTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var automationName = "New-Automation-Name";
        var client = CreateUnauthorizedClient();
        var entities = await SetUpTestEntities();

        // Act
        var request = Request(automationName);
        var response = await client.PatchAsync($"{Paths.AutomationPath}/{entities.AutomationId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPatchAutomation()
    {
        // Arrange
        var automationName = "New-Automation-Name";
        var client = CreateUnauthorizedClient();
        var entities = await SetUpTestEntities();

        // Act
        await AuthorizeClientAsUser(client);
        var request = Request(automationName);
        var successPatch = await client.PatchAsync($"{Paths.AutomationPath}/{entities.AutomationId}", request.Serialize());
        var getResponse = await client.GetAsync($"{Paths.AutomationPath}/{entities.AutomationId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, successPatch.StatusCode);
        await AssertNameChanged(getResponse, entities.AutomationId, automationName);
    }

    [Fact]
    public async Task MaliciousCanNotPatchAutomation()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var malicious = CreateUnauthorizedClient();
        var entities = await SetUpTestEntities();

        // Act
        await AuthorizeClientAsUser(client);
        await AuthorizeClientAsIntruder(malicious);
        var request = Request("automationName");
        var response = await malicious.PatchAsync($"{Paths.AutomationPath}/{entities.AutomationId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserWithoutPrivilegesCannotPatchAutomation()
    {
        // Arrange
        var automationName = "New-Automation-Name";
        var client = CreateUnauthorizedClient();
        var entities = await SetUpTestEntities();
        await PrepareHomeSharingForAdmin(entities.HomeId, DisplayPrivilege);
        var request = Request(automationName);

        // Act
        await AuthorizeClientAsAdmin(client);
        var patch = await client.PatchAsync($"{Paths.AutomationPath}/{entities.AutomationId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, patch.StatusCode);
    }

    [Fact]
    public async Task FriendWithProperPrivilegeCanPatchAutomation()
    {
        // Arrange
        var automationName = "New-Automation-Name";
        var client = CreateUnauthorizedClient();
        var entities = await SetUpTestEntities();

        // Act
        await AuthorizeClientAsAdmin(client);
        await PrepareHomeSharingForAdmin(entities.HomeId, ManagePrivilege);
        var request = Request(automationName);
        var successPatch = await client.PatchAsync($"{Paths.AutomationPath}/{entities.AutomationId}", request.Serialize());
        var getResponse = await client.GetAsync($"{Paths.AutomationPath}/{entities.AutomationId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, successPatch.StatusCode);
        await AssertNameChanged(getResponse, entities.AutomationId, automationName);
    }

    [Fact]
    public async Task PatchKeepsTriggers()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var triggerId = await AutomationAssertions.GetFirstTriggerId(client, entities.AutomationId);

        // Act
        var response = await client.PatchAsync($"{Paths.AutomationPath}/{entities.AutomationId}", Request("Kept-Triggers").Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var trigger = Assert.Single(await AutomationAssertions.GetTriggers(client, entities.AutomationId))!;
        Assert.Equal(triggerId, trigger["id"]!.GetValue<Guid>());
    }

    private static async Task AssertNameChanged(HttpResponseMessage getResponse, Guid automationId, string newName)
    {
        var jsonObj = JObject.Parse(await getResponse.Content.ReadAsStringAsync());
        var id = jsonObj["id"]?.ToString();
        var name = jsonObj["name"]?.ToString();

        Assert.Equal(automationId.ToString(), id);
        Assert.Equal(newName, name);
    }

    private static PatchAutomationRequest Request(string name) => new()
    {
        Name = name
    };
}
