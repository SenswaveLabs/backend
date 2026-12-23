using Microsoft.Extensions.DependencyInjection;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Initializers;
using Senswave.TestInfrastructure.TestSetup.Models.Common;
using Senswave.TestInfrastructure.TestSetup.Models.Users;
using Senswave.Users.Domain.ValueObjects;
using System.Net.Http.Json;

namespace Senswave.EndTests.Users.Auth;

[Trait("Collection", "EndTest")]
public class AccessTokenLifetimeTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const string Password = "SuperSecure123455!@#^%&";

    [Fact]
    public async Task LoginReturnsAccessTokenForFiveMinutes()
    {
        // Arrange
        var email = $"{Guid.NewGuid()}@gmail.com";

        using var scope = Factory.Services.CreateScope();
        await new TestUsersInitializer(scope).InitializeUsers(
        [
            new TestUser { Email = email, Password = Password, Role = RoleTypes.User }
        ]);

        var client = CreateUnauthorizedClient();

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { Email = email, Password });
        var token = await response.Content.ReadFromJsonAsync<AuthResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((int)TimeSpan.FromMinutes(5).TotalSeconds, token?.ExpiresIn);
    }
}
