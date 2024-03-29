using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Senswave.Abstractions.Persistence;

namespace Senswave.Infrastructure.Persistence;

public class DatabaseContextInitializer(IServiceProvider serviceProvider, ILogger<DatabaseContextInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var dbContextTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(x => x.GetTypes())
            .Where(x => typeof(DbContext).IsAssignableFrom(x) && !x.IsInterface && x != typeof(DbContext));

        using var scope = serviceProvider.CreateScope();
        foreach (var dbContextType in dbContextTypes)
        {
            if (scope.ServiceProvider.GetService(dbContextType) is not DbContext dbContext)
            {
                continue;
            }

            logger.LogInformation("Running migration for db context: {context}", dbContextType);
            await dbContext.Database.MigrateAsync(cancellationToken);
            logger.LogInformation("Finished running migrations for db context: {context}", dbContextType);
        }

        var initializers = scope.ServiceProvider
            .GetServices<IDatabaseInitializer>()
            .ToList();

        foreach (var initializer in initializers)
        {
            try
            {
                logger.LogInformation("Running the initializer: {initializer}", initializer.GetType().Name);
                await initializer.Initialize();
                logger.LogInformation("Initializer: {initializer} completed its tasks.", initializer.GetType().Name);
            }
            catch (Exception exception)
            {
                logger.LogError("An error occurred while initializing the database: {message}", exception.Message);
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
