using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.BrokerConnections.Entities;
using Senswave.DataSources.Domain.BrokerConnections.ValueObjects;
using Senswave.Users.Domain.Entity;

namespace Senswave.Api.Seed;

public class DataSourcesSeed(UserManager<User> userManager, 
    DataSourceContext databaseContext,
    ILogger<DataSourcesSeed> logger) : IDatabaseSeed
{
    public int Order => 1;

    private static BrokerConnection ConnectionSeed => new()
    {
        Name = "Seed Connection",
        Description = "This is a seed connection",
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
        BrokerCredentials = new BrokerCredentials
        {
            Username = "Seed",
            Password = "Seed123!",
        },
        BrokerInfo = new BrokerInfo
        {
            Url = "da9c85bf397c4910b03ad4656cf8cd67.s1.eu.hivemq.cloud",
            Port = 8883,
            ClientName = Guid.NewGuid().ToString(),
            Protocol = "tls",
        }
    };

    public async Task Seed()
    {
        logger.LogInformation("Seeding data sources...");
        var users = await userManager.Users.ToListAsync();

        foreach (var user in users)
        {
            await SeedUserConnection(user);
        }

        logger.LogInformation("Data sources seeded.");
    }

    private async Task SeedUserConnection(User user)
    {
        if (!UsersSeed.SeededUserEmail.Any(x => x == user.Email))
            return;

        var connectionExists = await databaseContext.BrokerConnections
            .AnyAsync(x => x.OwnerId == user.Id && x.BrokerInfo.Url == ConnectionSeed.BrokerInfo.Url);

        if (connectionExists)
            return;

        logger.LogInformation("Seeding default connection for user {user}", user.Email);

        var connection = ConnectionSeed;
        connection.OwnerId = user.Id;

        await databaseContext.AddAsync(connection);
        await databaseContext.SaveChangesAsync();
    }
}
