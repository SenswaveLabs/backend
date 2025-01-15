using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.Automations.Application;
using Senswave.Automations.Infrastructure;
using Senswave.Automations.Domain;
using Senswave.Infrastructure.Endpoints;

namespace Senswave.Automations.Api;

internal class AutomationsModule : ISenswaveModule
{
    public const string ModuleName = "Automations";

    public const string AutomationsTag = $"{ModuleName} - Automations";

    public string Name => "Automations";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(AutomationsModule).Assembly;

        services.AddAutomationsDomain(configuration);
        services.AddAutomationsApplication();
        services.AddAutomationsInfrastructure();
        services.AddMinimalApiEndpoints(assembly);
    }
}
