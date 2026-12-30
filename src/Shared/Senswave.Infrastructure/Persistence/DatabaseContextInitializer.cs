using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Persistence;

namespace Senswave.Infrastructure.Persistence;

public class DatabaseContextInitializer(IServiceProvider serviceProvider, ILogger<DatabaseContextInitializer> logger)
{
    public async Task Initialize()
    {
        logger.LogInformation("Initializing database.");

        using var scope = serviceProvider.CreateScope();

        foreach (var initializer in scope.ServiceProvider.GetServices<IDatabaseInitializer>())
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
