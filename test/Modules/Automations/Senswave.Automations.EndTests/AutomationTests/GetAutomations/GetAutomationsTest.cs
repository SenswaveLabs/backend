using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Xunit;

namespace Senswave.Automations.EndTests.AutomationTests.GetAutomations;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetAutomationsTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = CreateClient();
        var guids = await BaseGuids();

        // Act
        var response = await client.GetAsync($"{_baseAutomationsPath}/{guids["home"]}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanGetAutomations()
    {
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var guids = await BaseGuids();

        // Act
        var response = await client.GetAsync($"{_baseAutomationsPath}/{guids["home"]}");
        var idResponses = JsonSerializer.Deserialize<GetAutomationsResponse>(await response.Content.ReadAsStringAsync());
        Assert.NotNull(idResponses);
        var automationIds = idResponses.Items.Select(x => x.Id);
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(guids["automation"], automationIds);
    }
    
    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task FriendWithProperPrivilegeCanGetAutomations(string privilege)
    {
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        var guids = await BaseGuids();
        await PrepareHomeSharing(guids["home"], privilege);

        // Act
        var response = await friend.GetAsync($"{_baseAutomationsPath}/{guids["home"]}");
        var idResponses = JsonSerializer.Deserialize<GetAutomationsResponse>(await response.Content.ReadAsStringAsync());
        Assert.NotNull(idResponses);
        var automationIds = idResponses.Items.Select(x => x.Id);
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(guids["automation"], automationIds);
    }
    
    [Fact]
    public async Task MaliciousUserCanGetAutomations()
    {
        var malicious = CreateClient();
        await AuthorizeClientAsAdmin(malicious);
        var guids = await BaseGuids();

        // Act
        var response = await malicious.GetAsync($"{_baseAutomationsPath}/{guids["home"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    private async Task<IDictionary<string, Guid>> BaseGuids()
    {
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var conditionOperation = await PostBooleanOperation(device);
        var resultOperation = await PostBooleanOperation(device);

        var conditions = new List<PostConditionItemRequest>()
        {
            new PostConditionItemRequest
            {
                ConditionType = "Boolean",
                OperationId = conditionOperation,
                ConditionConfiguration = "{\"isOn\":  true}"
            }
        };

        var results = new List<PostResultItemRequest>()
        {
            new PostResultItemRequest
            {
                OperationId = resultOperation,
                ValueToSend = "justRandomString"
            }
        };

        var automation = await PostAutomation(home, conditions, results);
        
        return new Dictionary<string, Guid>
        {
            { "home", home }, { "device", device }, {"conditionOperation", conditionOperation},
            {"resultOperation", resultOperation}, {"automation", automation}
        };
    }
}