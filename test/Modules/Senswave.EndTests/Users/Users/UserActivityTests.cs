using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Initializers;
using Senswave.TestInfrastructure.TestSetup.Models.Common;
using Senswave.TestInfrastructure.TestSetup.Models.Users;
using Senswave.Users.Domain.ValueObjects;
using Senswave.Users.Infrastructure;
using System.Net.Http.Json;

namespace Senswave.EndTests.Users.Users;

[Trait("Collection", "EndTest")]
public class UserActivityTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const string Password = "SuperSecure123455!@#^%&";

    [Fact]
    public async Task UserWithoutRequestsHasNoActivity()
    {
        // Arrange
        var email = await CreateUserWithoutLogin();

        // Act
        var lastActiveAtUtc = await GetLastActiveAtUtc(email);

        // Assert
        Assert.Null(lastActiveAtUtc);
    }

    [Fact]
    public async Task AuthenticatedRequestSavesActivity()
    {
        // Arrange
        var startedAtUtc = DateTime.UtcNow.AddSeconds(-1);
        var (client, email, _) = await CreateClientWithConsent();

        // Act
        var response = await client.GetAsync(Paths.UsersPath);
        var lastActiveAtUtc = await GetLastActiveAtUtc(email);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(lastActiveAtUtc);
        Assert.True(lastActiveAtUtc >= startedAtUtc, $"Activity {lastActiveAtUtc:O} is older than the test start {startedAtUtc:O}.");
    }

    [Fact]
    public async Task LoginReturnsAccessTokenForFiveMinutes()
    {
        // Arrange
        var email = await CreateUserWithoutLogin();
        var client = CreateUnauthorizedClient();

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { Email = email, Password });
        var token = await response.Content.ReadFromJsonAsync<AuthResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((int)TimeSpan.FromMinutes(5).TotalSeconds, token?.ExpiresIn);
    }

    private async Task<string> CreateUserWithoutLogin()
    {
        var email = $"{Guid.NewGuid()}@gmail.com";

        using var scope = Factory.Services.CreateScope();
        await new TestUsersInitializer(scope).InitializeUsers(
        [
            new TestUser { Email = email, Password = Password, Role = RoleTypes.User }
        ]);

        return email;
    }

    private async Task<DateTime?> GetLastActiveAtUtc(string email)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<UsersContext>();

        return await context.Users
            .AsNoTracking()
            .Where(user => user.Email == email)
            .Select(user => user.LastActiveAtUtc)
            .SingleAsync();
    }
}
