using System.Net;
using System.Text.Json;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Xunit;

namespace Senswave.Automations.EndTests.AutomationTests.GetAutomation;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetAutomationTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var guids = await BaseGuidsAutomation();
        
        // Act
        var response = await client.GetAsync($"{_baseAutomationsPath}/{guids["automation"]}/display");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanGetAutomation()
    {
        // Arrange
        var client = CreateClient();
        var guids = await BaseGuidsAutomation();
        
        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseAutomationsPath}/{guids["automation"]}/display");
        var automationDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(automationDto);
        Assert.Equal(guids["automation"], automationDto.Id);
    }
    
    
    [Fact]
    public async Task UserCanNotGetNotExistingAutomation()
    {
        // Arrange
        var client = CreateClient();
        
        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseAutomationsPath}/{Guid.NewGuid()}/display");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task MaliciousUserCanNotGetAutomation()
    {
        // Arrange
        var client = CreateClient();
        var guids = await BaseGuidsAutomation();
        
        // Act
        await AuthorizeClientAsIntruder(client);
        var response = await client.GetAsync($"{_baseAutomationsPath}/{guids["automation"]}/display");
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    
    
    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task UserWithProperPrivilegeCanGetAutomation(string privilege)
    {
        // Arrange
        var client = CreateClient();
        var guids = await BaseGuidsAutomation();
        
        // Act
        await PrepareHomeSharing(guids["home"], privilege);
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync($"{_baseAutomationsPath}/{guids["automation"]}/display");
        var automationDto = JsonSerializer.Deserialize<IdResponse>(await response.Content.ReadAsStringAsync());

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(automationDto);
        Assert.Equal(guids["automation"], automationDto.Id);
    }
    
    
}