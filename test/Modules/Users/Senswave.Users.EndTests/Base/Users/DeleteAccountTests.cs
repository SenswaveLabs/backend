using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.Users.Infrastructure;

namespace Senswave.Users.EndTests.Base.Users;

[Trait("Collection", "EndTest")]
public class DeleteAccountTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const string Path = $"{Paths.UsersPath}/account";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = CreateUnauthorizedClient();

        // Act
        var response = await client.DeleteAsync(Path);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task EndpointRemovesUserWithData()
    {
        // Arrange
        var (client, email, _) = await CreateClientWithConsent();
        var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<UsersContext>();


        // Act
        var userExistsBefore = await context.Users
            .AnyAsync(x => x.Email == email);

        var dataSourceId = await client.PostBrokerDataSource();

        var brokerId = await client.PostDataSourceBroker();
        var homeId = await client.PostHome();
        var roomId =  await client.PostRoom(homeId, "Living Room");
        await client.PutBrokerForHome(brokerId, homeId);



        var response = await client.DeleteAsync(Path);

        var userDoesNotExistAfter = await context.Users
            .AnyAsync(x => x.Email == email);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
