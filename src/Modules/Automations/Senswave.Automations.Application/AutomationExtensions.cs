using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Senswave.Automations.Application;

public static class AutomationExtensions
{
    public static IServiceCollection AddAutomationsApplication(this IServiceCollection services)
    {
        var assembly = typeof(AutomationExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
