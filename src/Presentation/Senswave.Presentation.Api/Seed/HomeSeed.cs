using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Infrastructure;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Homes.Infrastructure;
using Senswave.Homes.Infrastructure.Migrations;
using Senswave.Users.Domain.Entity;

namespace Senswave.Api.Seed;

public class HomeSeed(UserManager<User> userManager,
                        HomeContext databaseContext,
                        DataSourceContext dataSourceContext,
                        ILogger<DataSourcesSeed> logger) : IDatabaseSeed
{
    public int Order => 2;

    public async Task Seed()
    {
        logger.LogInformation("Seeding homes...");

        await SeedHomesForUser("admin@gmail.com");
        await SeedHomesForUser("user@gmail.com");
    }

    private async Task SeedHomesForUser(string email)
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

        var broker = await dataSourceContext.Brokers
            .Where(x => x.OwnerId == user.Id)
            .FirstAsync();

        if (broker == null)
        {
            logger.LogInformation("Broker doesn't exist for user {user}", user.Email);
            return;
        }

        logger.LogInformation("Sedding home for user {user}", user.Email);

        var dataSource = dataSourceContext.Brokers
            .First(x => x.OwnerId == user.Id);

        var home = SeedHome(user.Id, $"My Home", dataSource.Id);
        var home2 = SeedHome(user.Id, $"My Home Copy", dataSource.Id);

        await databaseContext.Homes.AddRangeAsync(home, home2);
        await databaseContext.SaveChangesAsync();
    }

    private static Home SeedHome(Guid userId, string homeName, Guid defaultBroker)
        => new()
        {
            CreatedAtUtc = DateTime.UtcNow,
            Name = homeName,
            Description = "My home",
            Icon = "planet-outline",
            OwnerId = userId,
            DefaultBrokerId = defaultBroker,
            Location = SeedLocation(),
            Rooms = SeedRooms(),
        };

    private static ICollection<Room> SeedRooms()
        => 
        [
            new Room { Name = "Living Room", },
            new Room { Name = "Beedroom", },
            new Room { Name = "Kitchen", },
            new Room { Name = "Garage", },
        ];

    private static Location SeedLocation()
        => new()
        {
            Country = "Poland",
            City = "Warsaw",
            Street = "Marszałkowska",
            HouseNumber = "21a",
            Latitude = 75.1,
            Longitude = 89.2,
        };
}