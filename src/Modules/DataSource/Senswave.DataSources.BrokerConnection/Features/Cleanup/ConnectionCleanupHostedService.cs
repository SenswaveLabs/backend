//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Options;
//using Senswave.DataSources.Domain.Connection.Clients;
//using Senswave.DataSources.Domain.Connection.Models;
//using Senswave.DataSources.Domain.Connection.Repositories;
//using Senswave.DataSources.Domain.Connection.Services;

//namespace Senswave.DataSources.Application.Connection.Features.ConnectionCleanup;

////TODO: Fix
//public class ConnectionCleanupHostedService(
//    IConnectionClientService connectionClientService,
//    IServiceScopeFactory scopeFactory,
//    IOptions<ConnectionCleanupConfiguration> cleanupOptions,
//    ILogger<ConnectionCleanupHostedService> logger)
//    : BackgroundService
//{
//    private readonly ConnectionCleanupConfiguration _configuration = cleanupOptions?.Value
//        ?? throw new ArgumentNullException("Missing cleanup configuration");

//    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        if (!_configuration.Enabled)
//        {
//            logger.LogInformation("Connection Cleaner Service is disabled.");
//            return;
//        }

//        logger.LogInformation("Connection Cleaner Service is starting.");

//        await StartMonitoring(stoppingToken);

//        logger.LogInformation("Connection Cleaner Service is stopping.");
//    }

//    public async Task StartMonitoring(CancellationToken stoppingToken)
//    {
//        var delay = TimeSpan.FromMinutes(_configuration.CleanupSpanMinutes);

//        // No need to start immediately
//        await Task.Delay(delay, stoppingToken);

//        while (!stoppingToken.IsCancellationRequested)
//        {
//            await StopOutdatedConnections(stoppingToken);

//            await Task.Delay(delay, stoppingToken);
//        }
//    }

//    public async Task StopOutdatedConnections(CancellationToken stoppingToken)
//    {
//        int page = 0;
//        var scope = scopeFactory.CreateScope();

//        IConnectionHostingRepository repository = scope.ServiceProvider
//            .GetService(typeof(IConnectionHostingRepository)) as IConnectionHostingRepository
//            ?? throw new InvalidCastException("Invalid repository found.");

//        while (!stoppingToken.IsCancellationRequested)
//        {
//            var clients = await repository
//                .GetBrokers(page, _configuration.BatchSize, stoppingToken);

//            foreach (var client in clients)
//                await StopConnectionIfRequired(client);

//            if (clients.Count != _configuration.BatchSize)
//                break;

//            page++;
//        }
//    }

//    private async Task StopConnectionIfRequired(ConnectionClientIdentifier client)
//    {
//        var exists = connectionClientService.ConnectionExists(client.ConnectionId);

//        if (!exists)
//            return;

//        var connectionResult = connectionClientService.GetConnection(client.ConnectionId);

//        if (IsNotCandidateForCleanup(connectionResult))
//            return;

//        if (!ShouldBeRemoved(connectionResult.Data))
//            return;

//        logger.LogInformation("Connection {connectionId} is transferred for cleanup.", client.ConnectionId);
//        await connectionClientService.StopAndRemoveConnection(client.ConnectionId);
//        logger.LogInformation("Connection {connectionId} has been removed.", client.ConnectionId);
//    }

//    private bool ShouldBeRemoved(IConnectionClient connection)
//        => DateTime.UtcNow - connection.StoppedWorkingUtc > TimeSpan.FromMinutes(_configuration.ConnectionSpanMinutes);

//    private static bool IsNotCandidateForCleanup(IResult<IConnectionClient> result)
//        => result.IsFailure || result.Data.IsWorking;
//}
