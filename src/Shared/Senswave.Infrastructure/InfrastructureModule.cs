using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Contexts;
using Senswave.Infrastructure.Behaviors;
using Senswave.Infrastructure.Contexts;
using Senswave.Infrastructure.Messaging.Extensions;
using Senswave.Infrastructure.Middlewares;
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

        // Cache
        services.AddDistributedMemoryCache();

        // Http
        services.AddOptions();
        services.AddProblemDetails();

        services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(GlobalExceptionHandler).Assembly));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddScoped<TimingMiddleware>();

        services.AddHttpContextAccessor();
        services.AddScoped<IRequestContext, UserRequestContext>();
    }
}
