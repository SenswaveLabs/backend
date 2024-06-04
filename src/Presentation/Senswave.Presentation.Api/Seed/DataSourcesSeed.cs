using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.ValueObjects;
using Senswave.DataSources.Domain.Connection.Services;
using Senswave.DataSources.Infrastructure;
using Senswave.Users.Domain.Entity;

namespace Senswave.Api.Seed;

public class DataSourcesSeed(UserManager<User> userManager, 
    DataSourceContext databaseContext,
    IConnectionClientService connectionService,
    ILogger<DataSourcesSeed> logger) : IDatabaseSeed
{
    public int Order => 1;
    
    public static string HiveMqUrl => "da9c85bf397c4910b03ad4656cf8cd67.s1.eu.hivemq.cloud";

    private static Broker ConnectionSeed(int index) => new()
    {
        Name = $"{Guid.NewGuid().ToString()[..15]}-{index}",
        Description = "This is a seed connection",
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
        BrokerInfo = new BrokerInfo
        {
            Url = HiveMqUrl,
            Port = 8883,
            ClientName = Guid.NewGuid().ToString(),
            ProtocolVersion = BrokerProtocolVersion.MqttV5,
        }
    };

    private static Subscribtion SubscribtionSeed(Broker broker) => new()
    {
        Id = Guid.NewGuid(),
        Broker = broker,
        Topic = $"Seed/Topic/{Guid.NewGuid()}",
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
    };

    public async Task Seed()
    {
        logger.LogInformation("Seeding data sources...");
        var allUsers = await userManager.Users.ToListAsync();

        var ids = new List<Guid>();
        var seedUsers = allUsers
            .Where(user => UsersSeed.SeededUserEmail.Any(x => x == user.Email))
            .ToList();

        foreach(var user in seedUsers)
        {
            var id = await SeedUserConnection(user, seedUsers.IndexOf(user) + 1);
            if (id != Guid.Empty)
                ids.Add(id);
        }

        logger.LogInformation("Data sources seeded.");

        logger.LogInformation("Starting seeded connections.");

        foreach(var id in ids)
        {
            var broker = await databaseContext.Brokers
                .Include(x => x.Subscribtions)
                .FirstOrDefaultAsync(x => x.Id == id);

            var status = await connectionService.AddAndStartConnection(id, broker!.BrokerInfo, "Seed1", "Seed123!", broker.Subscribtions);
        
            logger.LogInformation("Connection {id} started with status {status}", id, status.IsSuccess);
        }

        logger.LogInformation("Seeded connections started.");
    }

    private async Task<Guid> SeedUserConnection(User user, int count)
    {
        var existingConnection = await databaseContext.Brokers
            .FirstOrDefaultAsync(x => x.OwnerId == user.Id && x.BrokerInfo.Url == HiveMqUrl);

        if (existingConnection is not null)
            return existingConnection.Id;

        logger.LogInformation("Seeding default connection for user {user}", user.Email);

        var connection = ConnectionSeed(count);
        connection.OwnerId = user.Id;

        var subscribtion = SubscribtionSeed(connection);
        connection.Subscribtions.Add(subscribtion);

        await databaseContext.AddAsync(connection);
        await databaseContext.SaveChangesAsync();

        return connection.Id;
    }
}
