using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Senswave.Homes.Application;

public static class UserExtensions
{
    public static IServiceCollection AddUsersApplication(this IServiceCollection services)
    {
        var assembly = typeof(UserExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        return services;
    }
}