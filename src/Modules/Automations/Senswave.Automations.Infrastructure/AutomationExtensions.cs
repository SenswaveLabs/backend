using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Infrastructure.Repositories;

namespace Senswave.Automations.Infrastructure;

public static class AutomationExtensions
{
    public static IServiceCollection AddAutomationsInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AutomationContext>();

        services.AddScoped<IQueryAutomationRepository, QueryAutomationRepository>();
        services.AddScoped<ICommandAutomationRepository, CommandAutomationRepository>();

        return services;
    }
}
