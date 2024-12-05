using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using Senswave.Automations.Infrastructure;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Xunit;

namespace Senswave.Automations.EndTests.AutomationTests.PostAutomation;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PostAutomationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = CreateClient();
        var guids = await BaseGuids();

        var request = CreateRequest(guids["home"], guids["conditionOperation"],
            guids["resultOperation"]);

        // Act
        var response = await client.PostAsync(_baseAutomationsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPostAutomation()
    {
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var guids = await BaseGuids();

        var request = CreateRequest(guids["home"], guids["conditionOperation"],
            guids["resultOperation"]);

        // Act
        var response = await client.PostAsync(_baseAutomationsPath, request.Serialize());
        var responseDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());
        Assert.NotNull(responseDto);
        
        var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
        var automation = await context.Automations
            .FirstOrDefaultAsync(x => x.Id == responseDto!.Id);
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(automation);
    }
    
    [Fact]
    public async Task CanNotHaveTwoAutomationsWithTheSameNameAmongOneHome()
    {
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var guids = await BaseGuids();

        var request = CreateRequest(guids["home"], guids["conditionOperation"],
            guids["resultOperation"]);

        // Act
        var response = await client.PostAsync(_baseAutomationsPath, request.Serialize());
        var copyPost = await client.PostAsync(_baseAutomationsPath, request.Serialize());
        
        var responseDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());
        Assert.NotNull(responseDto);
        
        var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
        var automation = await context.Automations
            .FirstOrDefaultAsync(x => x.Id == responseDto!.Id);
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, copyPost.StatusCode);
        Assert.NotNull(automation);
    }
    
    [Fact]
    public async Task CanNotExistsAutomationWithBadConditionConfiguration()
    {
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var guids = await BaseGuids();

        var request = CreateRequest(guids["home"], guids["conditionOperation"],
            guids["resultOperation"]);
        request.Conditions[0].ConditionConfiguration = "{\"definitelyWrongConfiguration\" : 25}";

        // Act
        var serialized = request.Serialize();
        var str = await serialized.ReadAsStringAsync();
        var response = await client.PostAsync(_baseAutomationsPath, serialized);
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    
    [Theory]
    [InlineData(_managePrivilege, _invokePrivilege)]
    [InlineData(_managePrivilege, _managePrivilege)]
    public async Task FriendWithProperPrivilegeCanPostAutomation(string homePrivilege, string privilege)
    {
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        
        var guids = await BaseGuids();
        await PrepareHomeSharing(guids["home"], homePrivilege);
        await PrepareDeviceSharing(privilege, guids["device"]);
        
        var request = CreateRequest(guids["home"], guids["conditionOperation"],
            guids["resultOperation"]);
        request.Conditions[0].ConditionConfiguration = "{\"definitelyWrongConfiguration\" : 25}";

        // Act
        var response = await friend.PostAsync(_baseAutomationsPath, request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    
    
    [Theory]
    [InlineData(_displayPrivilege, _displayPrivilege)]
    [InlineData(_displayPrivilege, _invokePrivilege)]
    [InlineData(_displayPrivilege, _managePrivilege)]
    [InlineData(_managePrivilege, _displayPrivilege)]
    public async Task FriendWithNonProperPrivilegeCanNotPostAutomation(string homePrivilege, string devicePrivilege)
    {
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        
        var guids = await BaseGuids();
        await PrepareHomeSharing(guids["home"], homePrivilege);
        await PrepareDeviceSharing(devicePrivilege, guids["device"]);
        
        var request = CreateRequest(guids["home"], guids["conditionOperation"],
            guids["resultOperation"]);
        request.Conditions[0].ConditionConfiguration = "{\"definitelyWrongConfiguration\" : 25}";

        // Act
        var response = await friend.PostAsync(_baseAutomationsPath, request.Serialize());
        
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
        
        return new Dictionary<string, Guid>
        {
            { "home", home }, { "device", device }, {"conditionOperation", conditionOperation},
            {"resultOperation", resultOperation}
        };
    }
    
    private PostAutomationRequest CreateRequest(Guid homeId, Guid conditionOperationId, Guid resultOperationId)
        => new PostAutomationRequest
        {
            HomeId = homeId,
            Name = "Automation-Test",
            Description = "This is test automation",
            Icon = "gear",
            ConditionConnector = "And",
            Conditions = [CreateCondition(conditionOperationId)],
            Results = [CreateResult(resultOperationId)]
        };

    private PostConditionItemRequest CreateCondition(Guid operationId)
        => new PostConditionItemRequest
        {
            OperationId = operationId,
            ConditionType = "Boolean",
            ConditionConfiguration = "{\"isOn\":  true}"
        };

    private PostResultItemRequest CreateResult(Guid operationId)
        => new PostResultItemRequest
        {
            OperationId = operationId,
            ValueToSend = "1"
        };




}