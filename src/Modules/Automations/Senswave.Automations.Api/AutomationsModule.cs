using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.Automations.Application;
using Senswave.Automations.Infrastructure;
using Senswave.Automations.Domain;

namespace Senswave.Automations.Api;

internal class AutomationsModule : ISenswaveModule
{
    public string Name => "Automations";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAutomationsDomain(configuration)
            .AddAutomationsApplication()
            .AddAutomationsInfrastructure();
    }

    public void Use(IApplicationBuilder app)
    {
       
    }
}
