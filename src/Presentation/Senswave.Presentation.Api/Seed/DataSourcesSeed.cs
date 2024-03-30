using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Senswave.DataSource.Domain;
using Senswave.DataSource.Domain.Connections.Entities;
using Senswave.DataSource.Domain.Connections.ValueObjects;
using Senswave.Users.Domain.Entity;

namespace Senswave.Api.Seed;

public class DataSourcesSeed(UserManager<User> userManager, DataSourceContext databaseContext) : IDatabaseSeed
{
    public int Order => 1;

    private static BrokerConnection ConnectionSeed => new BrokerConnection
    {
        Name = "Seed Connection",
        Description = "This is a seed connection",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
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
        var users = await userManager.Users.ToListAsync();

        foreach (var user in users)
        {
            await SeedUserConnection(user);
        }
    }

    private async Task SeedUserConnection(User user)
    {
        if (!UsersSeed.SeededUserEmail.Any(x => x == user.Email))
            return;

        var connectionExists = await databaseContext.BrokerConnections
            .AnyAsync(x => x.OwnerId == user.Id && x.BrokerInfo.Url == ConnectionSeed.BrokerInfo.Url);

        if (connectionExists)
            return;

        var connection = ConnectionSeed;
        connection.OwnerId = user.Id;

        await databaseContext.AddAsync(connection);
        await databaseContext.SaveChangesAsync();
    }
}
