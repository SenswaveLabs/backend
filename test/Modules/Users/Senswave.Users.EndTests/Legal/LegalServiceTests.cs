using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.Users.Infrastructure;
using Senswave.Users.Infrastructure.Services;

namespace Senswave.Users.EndTests.Legal;

[Trait("Collection", "EndTest")]
public class LegalServiceTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ValidPrivacyPolicyInDatabase()
    {
        //TODO: 
        // - Put Cookie policy in privacy policy
        // - Add that Łukasz kolber is operator and if we refere To companyu means moja działalnosc
        // - dodaj sekcje ze jestem administratorem danych  - to w privacy policy?

        // Arrange
        using var scope = Factory.Server.Services.CreateScope();
        var client = CreateUnauthorizedClient();

        // Act
        var context = scope.ServiceProvider.GetRequiredService<UsersContext>();

        var latestInDir = GetLatestVersion(LagalPpAndTcService.TermsAndConditionsDirPath);\

        var latest = await context.PrivacyPolicies
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync();

        // Assert
        Assert.NotNull(latest);
        Assert.Equal(latestInDir, latest.Version);
        Assert.Contains("Privacy Policy", latest.Content);
    }

    [Fact]
    public async Task ValidTermsInDatbase()
    {
        // Arrange
        using var scope = Factory.Server.Services.CreateScope();
        var client = CreateUnauthorizedClient();

        // Act
        var context = scope.ServiceProvider.GetRequiredService<UsersContext>();

        var latestInDir = GetLatestVersion(LagalPpAndTcService.TermsAndConditionsDirPath);

        var latest = await context.TermsAndConditions
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync();

        // Assert
        Assert.NotNull(latest);
        Assert.Equal(latestInDir, latest.Version);
        Assert.Contains("Terms and Conditions", latest.Content);
    }


    private string GetLatestVersion(string dirPath)
    {
        if (!Directory.Exists(dirPath))
            throw new InvalidOperationException("Missing directory.");

        var versionDirs = Directory.GetDirectories(dirPath);

        if (versionDirs.Length == 0)
            throw new InvalidOperationException($"{dirPath} does not exist");

        var latestVersionDir = versionDirs
            .Select(d => new
            {
                Path = d,
                Version = Version.Parse(new DirectoryInfo(d).Name)
            })
            .Where(x => x.Version != null)
            .OrderByDescending(x => x.Version)
            .FirstOrDefault();

        return latestVersionDir!.Version.ToString();
    }
}
