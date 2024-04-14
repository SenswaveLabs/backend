using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Services;

namespace Senswave.DataSources.Application;

public class BrokerConnectionInitializer(IBrokerConnectionService brokerConnectionService,
    IServiceScopeFactory serviceScopeFactory,
    ILogger<BrokerConnectionInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<DataSourceContext>();

        var brokersCount = await context.Brokers.CountAsync();

        var batchSize = 10;

        for (var i = 0; i < brokersCount;)
        {
            if (brokersCount - i > batchSize)
            {
                var batch = context.Brokers
                    .Skip(i)
                    .Take(batchSize)
                    .OrderBy(b => b.Id)
                    .Include(b => b.Subscribtions)
                    .ToList();

                foreach (var broker in batch)
                {
                    await InitializeBroker(broker);
                }

                i += batchSize;
            }
            else
            {
                var broker = context.Brokers
                    .Skip(i)
                    .Take(1)
                    .Include(b => b.Subscribtions)
                    .OrderBy(b => b.Id)
                    .First();

                await InitializeBroker(broker);

                i += 1;
            }
        }

        logger.LogInformation("[BCI], broker connections initialized.");
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private async Task InitializeBroker(Broker broker)
    {
        logger.LogInformation("[BCI], starting broker: {brokerId}.", broker.Id);
        await brokerConnectionService.CreateConnection(broker, broker.Subscribtions);
    }
}
