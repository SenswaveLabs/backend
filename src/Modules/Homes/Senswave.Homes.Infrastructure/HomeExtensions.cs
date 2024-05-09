using MassTransit.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Infrastructure.Homes.Consumers.DefaultBroker;
using Senswave.Homes.Infrastructure.Homes.Consumers.HomeOwner;
using Senswave.Homes.Infrastructure.Homes.Consumers;
using Senswave.Homes.Infrastructure.Homes.Repositories;

namespace Senswave.Homes.Infrastructure;

public static class HomeExtensions
{
    public static IServiceCollection AddHomesInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<HomeContext>();

        services.AddScoped<IHomeRepository, HomesRepository>();
        services.AddScoped<IHomeSharingRepository, HomeSharingRepository>();
        services.AddScoped<IRoomRepository, RoomsRepository>();

        services.RegisterConsumer<HomeAccessConsumer>();
        services.RegisterConsumer<DefaultBrokerConsumer>();
        services.RegisterConsumer<HomeOwnerConsumer>();

        return services;
    }
}