using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Senswave.Api.Seed.Params;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Users.Domain.Entity;

namespace Senswave.Api.Seed;

public class HomeSeed(UserManager<User> userManager, 
                        HomeContext databaseContext,
                        ILogger<DataSourcesSeed> logger,
                        LocationParams locationParams): IDatabaseSeed
{
    public int Order => 3;
    
    
    
    private Home SeedHome(Guid LocationId, String UserID) => new Home()
    {
        CreatedAtUtc = DateTime.UtcNow,
        Name = "My home",
        Description = "My home",
        Icon = "default-icon",
        LocationId = LocationId,
        OwnerId = UserID
    };
    
    public async Task Seed()
    {
        logger.LogInformation("Seeding homes...");
      
        var users = await userManager.Users.ToListAsync();

        var guids = locationParams.locationParams.Select(x => x.Item4).ToList();
        
        var locations = await databaseContext.Locations
            .Where(location => guids.Contains(location.Id)).ToListAsync();
        
        
        int userIterator = 0;
        foreach (var location in locations)
        {
            var user = users[userIterator % users.Count];
            await SeedUserHome(user, location);
            userIterator++;
        }
        
    }

    private async Task SeedUserHome(User user, Location location)
    {
        if (!UsersSeed.SeededUserEmail.Any(x => x == user.Email))
            return;

        var homeExists = await databaseContext.Homes
            .AnyAsync(x => user.Id == x.OwnerId && x.LocationId == location.Id);

        if (homeExists)
        {
            logger.LogInformation("Home for user {user} already exists", user.Email);
            return;
        }
        
        logger.LogInformation("Sedding home for user {user}", user.Email);

        var home = SeedHome(location.Id, user.Id);

        await databaseContext.Homes.AddAsync(home);
        await databaseContext.SaveChangesAsync();
    }
    
    
}