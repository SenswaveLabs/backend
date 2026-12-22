using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.EndTests.Homes.Homes;

/// <summary>
/// Audit dates come from the clock of the host. The test moves that clock, so it has its own class
/// and uses only a user it creates.
/// </summary>
[Trait("Collection", "EndTest")]
public class AuditTimestampsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private static readonly TimeSpan Tolerance = TimeSpan.FromSeconds(30);

    [Fact]
    public async Task SavedHomeTakesItsDatesFromTheHostClock()
    {
        // Arrange
        var (owner, email, password) = await CreateClientWithConsent();
        await AdvanceAndSignInAgain(owner, email, password, TimeSpan.FromDays(1));
        var expected = Time.GetUtcNow().UtcDateTime;

        // Act
        var homeId = await owner.PostHome();
        var home = await GetHome(homeId);

        // Assert
        Assert.InRange(home.CreatedAtUtc, expected - Tolerance, expected + Tolerance);
        Assert.Equal(home.CreatedAtUtc, home.UpdatedAtUtc);
    }

    [Fact]
    public async Task UpdateMovesOnlyTheUpdatedDate()
    {
        // Arrange
        var (owner, email, password) = await CreateClientWithConsent();
        var homeId = await owner.PostHome();
        var created = await GetHome(homeId);

        await AdvanceAndSignInAgain(owner, email, password, TimeSpan.FromHours(2));
        var request = RequestFactory.CreatePatchHome(name: Guid.NewGuid().ToString()[..20]).Serialize();

        // Act
        var response = await owner.PatchAsync($"{Paths.HomesPath}/{homeId}", request);
        var updated = await GetHome(homeId);

        // Assert
        Assert.True(response.IsSuccessStatusCode, $"Patch failed with {response.StatusCode}.");
        Assert.Equal(created.CreatedAtUtc, updated.CreatedAtUtc);
        Assert.True(updated.UpdatedAtUtc >= created.UpdatedAtUtc + TimeSpan.FromHours(2),
            $"Updated date {updated.UpdatedAtUtc:O} did not move past {created.UpdatedAtUtc:O} + 2 h.");
    }

    /// <summary>
    /// Moving the clock past the token lifetime signs the user out, so the client signs in again.
    /// </summary>
    private async Task AdvanceAndSignInAgain(HttpClient client, string email, string password, TimeSpan by)
    {
        Time.Advance(by);
        await Tests.AuthorizeClient(client, email, password);
    }

    private async Task<Home> GetHome(Guid homeId)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();

        return await context.Homes.AsNoTracking().SingleAsync(home => home.Id == homeId);
    }
}
