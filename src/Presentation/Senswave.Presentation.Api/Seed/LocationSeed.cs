using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Senswave.Api.Seed.Params;
using Senswave.DataSources.Domain;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Users.Domain.Entity;

namespace Senswave.Api.Seed;

public class LocationSeed(HomeContext databaseContext,
    ILogger<DataSourcesSeed> logger,
    LocationParams locationParams): IDatabaseSeed
{
    
    
    public int Order => 2;
    
    
    private static Location SeedLocation(String Country, String City, String Street, Guid id) => new Location()
    {
        Id = id,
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
        }
    };
    
    public async Task Seed()
    {
        logger.LogInformation("Seeding Locations...");
        
        foreach (var locationParam in locationParams.locationParams)
        {
            // Check if location exists in db
            var exists = await databaseContext.Locations
                .AnyAsync(x => x.Id == locationParam.Item4);

            if (exists)
            {
                logger.LogInformation("Location " + locationParam.Item1 + "has already exists");
                continue;
            }
            
            Location location = SeedLocation(locationParam.Item1, 
                                                    locationParam.Item2, 
                                                    locationParam.Item3,
                                                        locationParam.Item4);
            
            
            await databaseContext.AddAsync(location);
        }

        await databaseContext.SaveChangesAsync();
        logger.LogInformation("Seeded Locations");
    }
    
}