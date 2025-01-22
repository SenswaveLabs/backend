//using System.Net;
//using Senswave.TestInfrastructure.TestEnvironments.Base;
//using Senswave.TestInfrastructure.TestSetup.Models;
//using Xunit;

//namespace Senswave.Automations.EndTests.Base;

//[Collection("Base E2E Tests Collection")]
//[Trait("Collection", "EndTest")]
//public class DeleteAutomationTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
//{

//    [Fact]
//    public async Task ShouldBeSecuredEndpoint()
//    {
//        // Arrange
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        var response = await client.DeleteAsync($"{Paths.AutomationPath}/{guids["automation"]}");

//        // Assert
//        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//    }

//    [Fact]
//    public async Task OwnerCanDeleteAutomation()
//    {
//        // Arrange
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        await AuthorizeClientAsUser(client);
//        var response = await client.DeleteAsync($"{Paths.AutomationPath}/{guids["automation"]}");

//        // Assert
//        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
//    }

//    [Fact]
//    public async Task CanNotDeleteNotExistingAutomation()
//    {
//        // Arrange
//        var client = CreateClient();
//        var guids = await BaseGuidsAutomation();

//        // Act
//        await AuthorizeClientAsUser(client);
//        var response = await client.DeleteAsync($"{Paths.AutomationPath}/{Guid.NewGuid()}");

//        // Assert
//        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
//    }


//    [Theory]
//    [MemberData(nameof(HomePriviliges))]
//    public async Task HomeUsersWithPrivilegesCanNotDeleteAutomation(string privilege)
//    {
//        // Arrange
//        var notOwner = CreateClient();

//        var guids = await BaseGuidsAutomation();

//        // Act
//        await AuthorizeClientAsAdmin(notOwner);
//        await PrepareHomeSharingForAdmin(guids["home"], privilege);

//        var response = await notOwner.DeleteAsync($"{Paths.AutomationPath}/{guids["automation"]}");

//        // Assert
//        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
//    }
//}