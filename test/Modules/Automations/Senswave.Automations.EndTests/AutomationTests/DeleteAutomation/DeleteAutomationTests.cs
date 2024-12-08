using System.Net;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Xunit;

namespace Senswave.Automations.EndTests.AutomationTests.DeleteAutomation;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteAutomationTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var guids = await BaseGuids();

        // Act
        var response = await client.DeleteAsync($"{_baseAutomationsPath}/{guids["automation"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task OwnerCanDeleteAutomation()
    {
        // Arrange
        var client = CreateClient();
        var guids = await BaseGuids();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{_baseAutomationsPath}/{guids["automation"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task CanNotDeleteNotExistingAutomation()
    {
        // Arrange
        var client = CreateClient();
        var guids = await BaseGuids();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{_baseAutomationsPath}/{Guid.NewGuid()}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    
    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task HomeUsersWithPrivilegesCanNotDeleteAutomation(string privilege)
    {
        // Arrange
        var notOwner = CreateClient();
        
        var guids = await BaseGuids();

        // Act
        await AuthorizeClientAsAdmin(notOwner);
        await PrepareHomeSharing(guids["home"], privilege);
        
        var response = await notOwner.DeleteAsync($"{_baseAutomationsPath}/{guids["automation"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    

    private async Task<IDictionary<string, Guid>> BaseGuids()
    {
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        var device = await PostDevice(home);
        var condition = await PostBooleanOperation(device);
        var result = await PostBooleanOperation(device);

        var conditions = new List<PostConditionItemRequest>()
        {
            CreateCondition(condition)
        };

        var results = new List<PostResultItemRequest>()
        {
            CreateResult(result)
        };

        var automation = await PostAutomation(home, conditions, results);

        return new Dictionary<string, Guid>
        {
            { "home", home }, { "broker", broker }, { "device", device }, { "automation", automation }
        };

    }
    
}