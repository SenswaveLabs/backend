using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Homes.EndTests.HomesTests.PutHomeLocation;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PutHomeLocationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
   [Fact]
   public async Task ShouldBeSecuredEndpoint()
   {
      // Arrange
      var client = CreateClient();

      var houseNumber = "199";
      var home = await PostHome();
      var locationRequest = CreateRequest(houseNumber);
      
      // Act
      var response = await 
         client.PutAsync($"{_baseHomesPath}/{home}/location", locationRequest.Serialize());
      
      // Assert
      Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
   }

   [Fact]
   public async Task UserCanAddLocationToHome()
   {
      // Arrange
      var client = CreateClient();
      await AuthorizeClientAsUser(client);

      var houseNumber = "199";
      var home = await PostHome();
      var locationRequest = CreateRequest(houseNumber);
      
      // Act
      var response = await 
         client.PutAsync($"{_baseHomesPath}/{home}/location", locationRequest.Serialize());
      var getHomeResponse = await client.GetAsync($"{_baseHomesPath}/{home}");
      var homeData = JsonSerializer.Deserialize<GetHomeResponse>(await getHomeResponse.Content.ReadAsStringAsync());
      
      // Assert
      Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
      Assert.NotNull(homeData);
      Assert.Equal(houseNumber, homeData.Location.HouseNumber);
   }
   
   [Fact]
   public async Task MaliciousCanNotAddLocationToHome()
   {
      // Arrange
      var malicious = CreateClient();
      await AuthorizeClientAsAdmin(malicious);

      var houseNumber = "199";
      var home = await PostHome();
      var locationRequest = CreateRequest(houseNumber);
      
      // Act
      var response = await 
         malicious.PutAsync($"{_baseHomesPath}/{home}/location", locationRequest.Serialize());
      
      // Assert
      Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
   }
   
   [Fact]
   public async Task FriendWithGetPrivilegeCanNotPutHomeLocation()
   {
      // Arrange
      var friend = CreateClient();
      await AuthorizeClientAsAdmin(friend);

      var home = await PostHome();
      await PrepareHomeSharing(home, _getPrivilege);
      var locationRequest = CreateRequest("123");
      
      // Act
      var response = await 
         friend.PutAsync($"{_baseHomesPath}/{home}/location", locationRequest.Serialize());
      
      // Assert
      Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
   }
   
   [Fact]
   public async Task FriendWithManagePrivilegeCanPutHomeLocation()
   {
      await PrivilegeTestBody(_managePrivilege);
   }
   
   private async Task PrivilegeTestBody(string privilege)
   {
      // Arrange
      var friend = CreateClient();
      await AuthorizeClientAsAdmin(friend);

      var houseNumber = "199";
      var home = await PostHome();
      await PrepareHomeSharing(home, privilege);
      var locationRequest = CreateRequest(houseNumber);
      
      // Act
      var response = await 
         friend.PutAsync($"{_baseHomesPath}/{home}/location", locationRequest.Serialize());
      var getHomeResponse = await friend.GetAsync($"{_baseHomesPath}/{home}");
      var homeData = JsonSerializer.Deserialize<GetHomeResponse>(await getHomeResponse.Content.ReadAsStringAsync());
      
      // Assert
      Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
      Assert.NotNull(homeData);
      Assert.Equal(houseNumber, homeData.Location.HouseNumber);
   }
   
   private PutLocationRequest CreateRequest(string houseNumber)
      => new PutLocationRequest
      {
         Country = "Poland",
         City = "Kraków",
         Street = "Wroclawska",
         HouseNumber = houseNumber,
         Latitude = 1.0,
         Longitude = 1.0
      };


}