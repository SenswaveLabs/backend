using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Domain.Conditions;
using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Results;
using Senswave.Automations.Domain.Triggers;

namespace Senswave.Automations.Domain;

public static class AutomationsExtensions
{
    public static IServiceCollection AddAutomationsDomain(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AutomationOptions>(configuration.GetSection(AutomationOptions.SectionName));

        services.AddScoped<ConditionFactory>();
        services.AddScoped<ResultFactory>();
        services.AddScoped<TriggerFactory>();
        return services;
    }
}
