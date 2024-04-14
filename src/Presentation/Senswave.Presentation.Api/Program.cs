using MediatR;
using Senswave.Api.Seed;
using Senswave.Infrastructure.Persistence;
using Serilog;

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

        var databaseContextInitializer = scope.ServiceProvider.GetRequiredService<DatabaseContextInitializer>();
        await databaseContextInitializer.Initialize(CancellationToken.None);

        var z = scope.ServiceProvider.GetServices<INotificationHandler<INotification>>();
        var x = scope.ServiceProvider.GetServices<IRequestHandler<IRequest>>();

        await SeedDatabase(scope);

        await app.RunAsync();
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
