using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.DataSources.Infrastructure;

namespace Senswave.DataSources.Application;

public class BrokerConnectionInitializer(IBrokerConnectionService brokerConnectionService,
    IServiceScopeFactory serviceScopeFactory,
    ILogger<BrokerConnectionInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<DataSourceContext>();

        var brokersCount = await context.Brokers.CountAsync(cancellationToken);

        var batchSize = 10;

        for (var i = 0; i < brokersCount;)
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
