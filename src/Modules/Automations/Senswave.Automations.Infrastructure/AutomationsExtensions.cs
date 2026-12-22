using MassTransit.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Application.Diagnostics;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Infrastructure.Consumers;
using Senswave.Automations.Infrastructure.Repositories;
using Senswave.Automations.Infrastructure.Services;
using Senswave.Automations.Infrastructure.Workers;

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

        return services;
    }

    /// <summary>
    /// Registers the worker that reads automation counts for metrics. Only the statistics worker
    /// program calls this, because it runs as one instance.
    /// </summary>
    public static IServiceCollection AddAutomationsStatistics(this IServiceCollection services)
    {
        services.AddDbContext<AutomationsContext>();
        services.AddSingleton<AutomationsInventoryMetrics>();
        services.AddHostedService<AutomationsStatisticsWorker>();

        return services;
    }
}
