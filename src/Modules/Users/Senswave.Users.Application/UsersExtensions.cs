using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Senswave.Users.Application;

public static class UsersExtensions
{
    public static IServiceCollection AddUsersApplication(this IServiceCollection services)
    {
        var assembly = typeof(UsersExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        return services;
    }
}