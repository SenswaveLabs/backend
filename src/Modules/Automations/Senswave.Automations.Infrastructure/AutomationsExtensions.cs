using MassTransit.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Infrastructure.Consumers;
using Senswave.Automations.Infrastructure.Diagnostics;
using Senswave.Automations.Infrastructure.Repositories;
using Senswave.Automations.Infrastructure.Services;

namespace Senswave.Automations.Infrastructure;

public static class AutomationsExtensions
{
    public static IServiceCollection AddAutomationsInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AutomationsContext>();

        services.AddScoped<IQueryAutomationRepository, QueryAutomationRepository>();
        services.AddScoped<ICommandAutomationRepository, CommandAutomationRepository>();
        services.AddScoped<ICommandResultRepository, CommandResultRepository>();
        services.AddScoped<ICommandConditionRepository, CommandConditionRepository>();
        services.AddScoped<ICommandTriggerRepository, CommandTriggerRepository>();
        services.AddScoped<IAutomationUnitOfWork, AutomationUnitOfWork>();

        services.AddTransient<IAutomationActionService, AutomationActionService>();

        services.RegisterConsumer<AutomationTriggerConsumer>();
        services.RegisterConsumer<AutomationsRemovalConsumer>();
        services.RegisterConsumer<RemoveOperationsFromAutomationsConsumer>();
        services.RegisterConsumer<RemoveHomeAutomationsConsumer>();

        services.AddSingleton<AutomationsMetrics>();

        return services;
    }
}
