using Microsoft.Extensions.DependencyInjection;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.Users.Infrastructure;

namespace Senswave.Users.EndTests.Legal;

[Trait("Collection", "EndTest")]
public class LegalServiceTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ValidPrivacyPolicyInDatabase()
    {
        // Arrange
        using var scope = Factory.Server.Services.CreateScope();
        var client = CreateUnauthorizedClient();

        // Act
        var context = scope.ServiceProvider.GetRequiredService<UsersContext>();

        var latest = context.PrivacyPolicies
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefault();

        //var latestIn


        //// Assert
        //Assert.NotNull(latest);
        //Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        //Assert.Contains("Terms and Conditions", content);
    }
}
