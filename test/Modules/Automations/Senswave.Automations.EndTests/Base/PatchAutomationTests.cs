//using System.Net;
//using Newtonsoft.Json.Linq;
//using Senswave.TestInfrastructure.Extensions;
//using Senswave.TestInfrastructure.TestEnvironments.Base;
//using Senswave.TestInfrastructure.TestSetup.Models;
//using Xunit;

//namespace Senswave.Automations.EndTests.Base;

//[Collection("Base E2E Tests Collection")]
//[Trait("Collection", "EndTest")]
//public class PatchAutomationTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
//{
//    [Fact]
//    public async Task ShouldBeSecuredEndpoint()
//    {
//        // Arrange
//        var automationName = "New-Automation-Name";
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        var request = Request(automationName);
//        var response = await client.PatchAsync($"{Paths.AutomationPath}/{guids["automation"]}", request.Serialize());

//        // Assert
//        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//    }

//    [Fact]
//    public async Task UserCanPatchAutomation()
//    {
//        // Arrange
//        var automationName = "New-Automation-Name";
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        await AuthorizeClientAsUser(client);
//        var request = Request(automationName);
//        var response = await client.PatchAsync($"{Paths.AutomationPath}/{guids["automation"]}", request.Serialize());
//        var getResponse = await client.GetAsync($"{Paths.AutomationPath}/{guids["automation"]}");

//        // Assert
//        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
//        await AssertNameChanged(getResponse, guids["automation"], automationName);
//    }

//    [Fact]
//    public async Task MaliciousCanNotPatchAutomation()
//    {
//        // Arrange
//        var client = CreateClient();
//        var malicious = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        await AuthorizeClientAsUser(client);
//        await AuthorizeClientAsIntruder(malicious);
//        var request = Request("automationName");
//        var response = await malicious.PatchAsync($"{Paths.AutomationPath}/{guids["automation"]}", request.Serialize());

//        // Assert
//        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
//    }

//    [Fact]
//    public async Task UserWithoutPrivilegesCannotPatchAutomation()
//    {
//        // Arrange
//        var automationName = "New-Automation-Name";
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();
//        await PrepareHomeSharingForAdmin(guids["home"], _displayPrivilege);
//        var request = Request(automationName);

//        // Act
//        await AuthorizeClientAsAdmin(client);
//        var patch = await client.PatchAsync($"{Paths.AutomationPath}/{guids["automation"]}", request.Serialize());

//        // Assert
//        Assert.Equal(HttpStatusCode.BadRequest, patch.StatusCode);
//    }

//    [Fact]
//    public async Task FriendWithProperPrivilegeCanPatchAutomation()
//    {
//        // Arrange
//        var automationName = "New-Automation-Name";
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        await AuthorizeClientAsAdmin(client);
//        await PrepareHomeSharingForAdmin(guids["home"], _managePrivilege);
//        var request = Request(automationName);
//        var successPatch = await client.PatchAsync($"{Paths.AutomationPath}/{guids["automation"]}", request.Serialize());
//        var getResponse = await client.GetAsync($"{Paths.AutomationPath}/{guids["automation"]}");

//        // Assert
//        Assert.Equal(HttpStatusCode.NoContent, successPatch.StatusCode);
//        await AssertNameChanged(getResponse, guids["automation"], automationName);
//    }

//    private static async Task AssertNameChanged(HttpResponseMessage getResponse, Guid automationId, string newName)
//    {
//        var jsonObj = JObject.Parse(await getResponse.Content.ReadAsStringAsync());
//        var id = jsonObj["id"]?.ToString();
//        var name = jsonObj["name"]?.ToString();

//        Assert.Equal(automationId.ToString(), id);
//        Assert.Equal(newName, name);
//    }

//    private static PatchAutomationRequest Request(string name) => new()
//    {
//        Name = name
//    };
//}