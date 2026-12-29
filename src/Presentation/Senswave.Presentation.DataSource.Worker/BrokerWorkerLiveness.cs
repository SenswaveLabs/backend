using Senswave.DataSources.BrokerConnection.Interfaces;

namespace Senswave.Presentation.DataSource.Worker;

public class BrokerWorkerLiveness(
    IClientService clientService,
    TimeProvider timeProvider,
    ILogger<BrokerWorkerLiveness> logger) : BackgroundService
{
    private static readonly TimeSpan ReportInterval = TimeSpan.FromMinutes(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var (connected, disconnected) = clientService.CountClients();

            logger.LogInformation(
                "[ConnectedClients: {ConnectedClients}] [DisconnectedClients: {DisconnectedClients}] Worker is running.",
                connected,
                disconnected);

            await Task.Delay(ReportInterval, timeProvider, stoppingToken);
        }
    }
}
