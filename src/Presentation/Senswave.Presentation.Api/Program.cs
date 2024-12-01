using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Senswave.Infrastructure.Persistence;
using Serilog;

namespace Senswave.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var app = BuildHost(args);

        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            logger.LogInformation("Initializing application...");

            ListAvailableEndpoints(scope, logger);

            var databaseContextInitializer = scope.ServiceProvider.GetRequiredService<DatabaseContextInitializer>();
            await databaseContextInitializer.Initialize(CancellationToken.None);

            logger.LogInformation("Starting application...");
            await app.RunAsync();
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Application failed to start.");
        }
    }

    private static IHost BuildHost(string[] args)
    {
        var builder = Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder => webBuilder.UseStartup<Startup>())
            .ConfigureLogging(logging =>
            {
                logging.AddAzureWebAppDiagnostics();
            })
            .UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));

        return builder.Build();
    }

    private static void ListAvailableEndpoints(IServiceScope scope, ILogger<Program> logger)
    {
        var actionDescriptorCollectionProvider = scope.ServiceProvider.GetRequiredService<IActionDescriptorCollectionProvider>();

        foreach (var actionDescriptor in actionDescriptorCollectionProvider.ActionDescriptors.Items)
            if (actionDescriptor is ControllerActionDescriptor controllerActionDescriptor)
                logger.LogDebug("Controller: {controllerName}, Action: {action}", controllerActionDescriptor.ControllerName, controllerActionDescriptor.ActionName);
    }
}
