using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Users.Domain.Entity;

namespace Senswave.Api.Seed;

public class HomeSeed(UserManager<User> userManager, 
                        HomeContext databaseContext,
                        ILogger<DataSourcesSeed> logger): IDatabaseSeed
{
    public int Order => 2;
    private Home SeedHome(String UserID, String homeName) => new Home()
    {
        CreatedAtUtc = DateTime.UtcNow,
        Name = homeName,
        Description = "My home",
        Icon = "default-icon",
        OwnerId = UserID,
    };
    
    public async Task Seed()
    {
        logger.LogInformation("Seeding homes...");

        await SeedHomeForUser("admin@gmail.com");
        await SeedHomeForUser("user@gmail.com");
    }

    private async Task SeedHomeForUser(string email)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            logger.LogWarning("User with email {email} not found", user);
            return;
        }

        var homeExists = await databaseContext.Homes
            .Where(x => x.OwnerId == user.Id)
            .AnyAsync();

        if (homeExists)
        {
            logger.LogInformation("Home for user {user} already exists", user.Email);
            return;
        }

        logger.LogInformation("Sedding home for user {user}", user.Email);

        var home = SeedHome(user.Id, $"Domix {DateTime.UtcNow}");

        await databaseContext.Homes.AddAsync(home);
        await databaseContext.SaveChangesAsync();
    }
}