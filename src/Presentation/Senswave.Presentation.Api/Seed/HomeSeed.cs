using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Senswave.Api.Seed.Params;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Users.Domain.Entity;

namespace Senswave.Api.Seed;

public class HomeSeed(UserManager<User> userManager, 
                        HomeContext databaseContext,
                        ILogger<DataSourcesSeed> logger): IDatabaseSeed
{
    public int Order => 2;

    public List<string> homesNames = new List<string> { "Dom Rodzinny", "Mieszkanie", "Akademik" };
    
    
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
      
        var users = await userManager.Users.ToListAsync();

        int homeNameId = -1;
        foreach (var user in users)
        {
            // Everyone has got two homes
            for (int i = 0; i < 2; i++)
            {
                homeNameId++;
                await SeedUserHome(user, homesNames[homeNameId % homesNames.Count]);
            }
        }
    }

    private async Task SeedUserHome(User user, String homeName)
    {
        if (!UsersSeed.SeededUserEmail.Any(x => x == user.Email))
            return;

        var homeExists = await databaseContext.Homes
            .AnyAsync(home => home.Name == homeName);

        if (homeExists)
        {
            logger.LogInformation("Home for user {user} already exists", user.Email);
            return;
        }
        
        logger.LogInformation("Sedding home for user {user}", user.Email);

        var home = SeedHome(user.Id, homeName);

        await databaseContext.Homes.AddAsync(home);
        await databaseContext.SaveChangesAsync();
    }
    
    
}