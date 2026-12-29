using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Persistence;

namespace Senswave.Infrastructure.Persistence;

public class DatabaseContextInitializer(IServiceProvider serviceProvider, ILogger<DatabaseContextInitializer> logger)
{
    public async Task Initialize(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Migrating database.");

        var dbContextTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(x => x.GetTypes())
            .Where(x => typeof(DbContext).IsAssignableFrom(x) && !x.IsInterface && x != typeof(DbContext));

        using var scope = serviceProvider.CreateScope();
        foreach (var dbContextType in dbContextTypes)
        {
            if (scope.ServiceProvider.GetService(dbContextType) is not DbContext dbContext)
                continue;

            logger.LogInformation("[Context: {Context}] Running migration for database context.", dbContextType);
            await dbContext.Database.MigrateAsync(cancellationToken);
            logger.LogDebug("[Context: {Context}] Finished running migrations for database context.", dbContextType);
        }

        var initializers = scope.ServiceProvider
            .GetServices<IDatabaseInitializer>()
            .ToList();

        logger.LogInformation("Initializing database.");

        foreach (var initializer in initializers)
        {
            try
            {
                logger.LogInformation("[Initializer: {Initializer}] Running the initializer.", initializer.GetType().Name);
                await initializer.Initialize();
                logger.LogDebug("[Initializer: {Initializer}] Initializer completed its tasks.", initializer.GetType().Name);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while initializing the database.");
            }
        }
    }
}
