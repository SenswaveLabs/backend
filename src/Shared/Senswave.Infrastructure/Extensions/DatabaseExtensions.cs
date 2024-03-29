using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Infrastructure.Persistence;

namespace Senswave.Infrastructure.Extensions;

public static class DatabaseExtensions
{
    public static IServiceCollection AddModulePostgresDbContext<T>(this IServiceCollection services) where T : DbContext
    {
        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<PostgreSqlOptions>>();
        services.AddDbContext<T>(x => x.UseNpgsql(options.Value.ConnectionString));

        return services;
    }
}
