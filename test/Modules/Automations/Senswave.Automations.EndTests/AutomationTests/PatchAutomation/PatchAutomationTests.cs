using System.Net;
using Newtonsoft.Json.Linq;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Xunit;

namespace Senswave.Automations.EndTests.AutomationTests.PatchAutomation;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PatchAutomationTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var automationName = "New-Automation-Name";
        var client = CreateClient();
        var guids = await BaseGuidsAutomation();
        
        // Act
        var request = Request(automationName);
        var response = await client.PatchAsync($"{_baseAutomationsPath}/{guids["automation"]}", request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPatchAutomation()
    {
        // Arrange
        var automationName = "New-Automation-Name";
        var client = CreateClient();
        var guids = await BaseGuidsAutomation();
        
        // Act
        await AuthorizeClientAsUser(client);
        var request = Request(automationName);
        var response = await client.PatchAsync($"{_baseAutomationsPath}/{guids["automation"]}", request.Serialize());
        var getResponse = await client.GetAsync($"{_baseAutomationsPath}/{guids["automation"]}/display");
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await AssertNameChanged(getResponse, guids["automation"], automationName);
    }
    
    [Fact]
    public async Task MaliciousCanNotPatchAutomation()
    {
        // Arrange
        var client = CreateClient();
        var malicious = CreateClient();
        var guids = await BaseGuidsAutomation();
        
        // Act
        await AuthorizeClientAsUser(client);
        await AuthorizeClientAsIntruder(malicious);
        var request = Request("automationName");
        var response = await malicious.PatchAsync($"{_baseAutomationsPath}/{guids["automation"]}", request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    
    [Fact]
    public async Task UserWithProperPrivilegeCanPatchAutomation()
    {
        // Arrange
        var automationName = "New-Automation-Name";
        var client = CreateClient();
        var guids = await BaseGuidsAutomation();
        
        // Act
        await AuthorizeClientAsAdmin(client);
        await PrepareHomeSharing(guids["home"], _managePrivilege);
        var request = Request(automationName);
        var failedPatch = await client.PatchAsync($"{_baseAutomationsPath}/{guids["automation"]}", request.Serialize());
        await PrepareDeviceSharing(_invokePrivilege, guids["device"]);
        var successPatch = await client.PatchAsync($"{_baseAutomationsPath}/{guids["automation"]}", request.Serialize());
        var getResponse = await client.GetAsync($"{_baseAutomationsPath}/{guids["automation"]}/display");

        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, failedPatch.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, successPatch.StatusCode);
        await AssertNameChanged(getResponse, guids["automation"], automationName);
    }
    
    

    private async Task AssertNameChanged(HttpResponseMessage getResponse, Guid automationId, string newName)
    {
        var jsonObj = JObject.Parse(await getResponse.Content.ReadAsStringAsync());
        var id = jsonObj["id"]?.ToString();
        var name = jsonObj["name"]?.ToString();
        
        Assert.Equal(automationId.ToString(), id);
        Assert.Equal(newName, name);
    }

    private PatchAutomationRequest Request(string name)
        => new PatchAutomationRequest
        {
            Name = name
        };


}