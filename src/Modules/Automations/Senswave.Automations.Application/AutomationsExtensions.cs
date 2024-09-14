using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Senswave.Automations.Application;

public static class AutomationsExtensions
{
    public static IServiceCollection AddAutomationsApplication(this IServiceCollection services)
    {
        var assembly = typeof(AutomationsExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
