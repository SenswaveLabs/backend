using MediatR;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Senswave.Api.Seed;
using Senswave.Infrastructure.Persistence;
using Serilog;
using System.Net;

namespace Senswave.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder => webBuilder.UseStartup<Startup>())
            .UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));

        var app = builder.Build();

        using var scope = app.Services.CreateScope();

        ListAvailableEndpoints(scope);

        //Initialize database
        var databaseContextInitializer = scope.ServiceProvider.GetRequiredService<DatabaseContextInitializer>();
        await databaseContextInitializer.Initialize(CancellationToken.None);

        //Seed databases
        await SeedDatabase(scope);

        await app.RunAsync();
    }

    private static void ListAvailableEndpoints(IServiceScope scope)
    {
        var actionDescriptorCollectionProvider = scope.ServiceProvider.GetRequiredService<IActionDescriptorCollectionProvider>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        var actionDescriptors = actionDescriptorCollectionProvider.ActionDescriptors.Items;

        foreach (var actionDescriptor in actionDescriptors)
        {
            if (actionDescriptor is ControllerActionDescriptor controllerActionDescriptor)
            {
                var endpoint = $"{controllerActionDescriptor.ControllerName}/{controllerActionDescriptor.ActionName}";
                logger.LogInformation("Endpoint: {endpoint}", endpoint);
            }
        }
    }

    private static async Task SeedDatabase(IServiceScope scope)
    {
        var seeds = scope.ServiceProvider
            .GetServices<IDatabaseSeed>()
            .OrderBy(x => x.Order);

        foreach (var seed in seeds)
        {
            await seed.Seed();
        }
    }
}
