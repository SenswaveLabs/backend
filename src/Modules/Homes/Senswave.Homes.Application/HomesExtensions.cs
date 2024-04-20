using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Senswave.Homes.Application;

public static class HomesExtensions
{
    public static IServiceCollection AddHomesApplication(this IServiceCollection services)
    {
        var assembly = typeof(HomesExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        return services;
    }

}