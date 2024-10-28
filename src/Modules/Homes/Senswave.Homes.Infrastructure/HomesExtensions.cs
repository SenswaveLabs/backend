using MassTransit.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.Rooms.Features.GetRooms;
using Senswave.Homes.Domain.Rooms.Repositories;
using Senswave.Homes.Infrastructure.Homes.Consumers;
using Senswave.Homes.Infrastructure.Homes.Repositories;
using Senswave.Homes.Infrastructure.Rooms.Consumers;
using Senswave.Homes.Infrastructure.Rooms.Features.GetRooms;
using Senswave.Homes.Infrastructure.Rooms.Repositories;

namespace Senswave.Homes.Infrastructure;

public static class HomesExtensions
{
    public static IServiceCollection AddHomesInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<HomesContext>();

        services.AddScoped<IHomeRepository, HomesRepository>();
        services.AddScoped<IHomeSharingRepository, HomeSharingRepository>();
        services.AddScoped<IRoomRepository, RoomsRepository>();
        services.AddScoped<IGetRoomsRepository, GetRoomsRepository>();

        services.RegisterConsumer<HomeAccessConsumer>();
        services.RegisterConsumer<DefaultBrokerConsumer>();
        services.RegisterConsumer<RoomAccessConsumer>();
        services.RegisterConsumer<BrokerUsageConsumer>();

        services.AddScoped<IHomeSharingService, HomeSharingService>();

        return services;
    }
}