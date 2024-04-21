using Microsoft.EntityFrameworkCore;
using Senswave.Api.Seed.Params;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Api.Seed;

public class LocationSeed(HomeContext databaseContext,
    ILogger<DataSourcesSeed> logger,
    LocationParams locationParams): IDatabaseSeed
{
    
    
    public int Order => 3;
    
    
    private static Location SeedLocation(String Country, String City, String Street, Home home) => new Location()
    {
        Country = Country,
        City = City,
        Street = Street,
        HouseNumber = "21a",
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
        GeographicLocalisation = new GeographicLocalisation()
        {
            Latitude = 75.1,
            Longitude = 89.2
        },
        HomeId = home.Id,
        Home = home
        
    };
    
    public async Task Seed()
    {
        logger.LogInformation("Seeding Locations...");

        var homesSeeded = await databaseContext.Homes
            .AnyAsync(x => x.Location != null);

        if(homesSeeded)
        {
            logger.LogInformation("Locations already seeded");
            return;
        }

        var homes = await databaseContext.Homes
            .Include(home => home.Location)
            .ToListAsync();

        int localisationId = -1;
        foreach (var home in homes)
        {


            localisationId++;
            var exists = await databaseContext.Locations
                .AnyAsync(l => l.HomeId == home.Id);
            
            if (exists) continue;

            var length = locationParams.locationParams.Count;
            var locationParam = locationParams.locationParams[localisationId % length];
            var location = SeedLocation(locationParam.Item1, locationParam.Item2, locationParam.Item3, home);
            
            await databaseContext.Locations.AddAsync(location);
            await databaseContext.SaveChangesAsync();
        }
        
        logger.LogInformation("Seeded Locations");
    }
    
}