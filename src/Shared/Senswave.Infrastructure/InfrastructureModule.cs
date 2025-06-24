using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Contexts;
using Senswave.Infrastructure.Behaviors;
using Senswave.Infrastructure.Contexts;
using Senswave.Infrastructure.Messaging.Extensions;
using Senswave.Infrastructure.Persistence;

namespace Senswave.Infrastructure;

public static class InfrastructureModule
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Messaging
        services.AddMessaging(configuration);

        // Database
        services.Configure<PostgreSqlOptions>(configuration.GetSection(PostgreSqlOptions.SectionName));
        services.AddHealthChecks()
            .AddCheck<PostgresHealthCheck>("postgres");

        // Cache
        services.AddDistributedMemoryCache();

        // Http
        services.AddOptions();
        services.AddProblemDetails();

        services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(LoggingBehaviour<,>).Assembly));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        // Http Context
        services.AddHttpContextAccessor();
        services.AddScoped<IRequestContext, UserRequestContext>();
    }
}
