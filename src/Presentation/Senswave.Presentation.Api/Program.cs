using Senswave.Api.Seed;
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
        var seeds = scope.ServiceProvider
            .GetServices<IDatabaseSeed>()
            .OrderBy(x => x.Order);

        foreach (var seed in seeds)
        {
            await seed.Seed();
        }

        await app.RunAsync();
    }
}
