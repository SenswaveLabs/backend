using MassTransit.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Infrastructure.Brokers.Consumers;
using Senswave.DataSources.Infrastructure.Brokers.Features.ClientLogging;
using Senswave.DataSources.Infrastructure.Brokers.Features.MessageReceivedFromDevice;
using Senswave.DataSources.Infrastructure.Brokers.Features.PublishMessageToDevice;
using Senswave.DataSources.Infrastructure.Brokers.Repositories;

namespace Senswave.DataSources.Infrastructure;

public static class DataSourceExtensions
{
    public static IServiceCollection AddDataSourcesInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<DataSourceContext>();

        services.AddScoped<IBrokerRepository, BrokerRepository>();
        services.AddScoped<ISubscribtionRepository, SubscribtionRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IConnectionRepository, ConnectionRepository>();
        services.AddScoped<IConnectionHostingRepository, ConnectionHostingRepository>(); // TODO: to remove

        services.RegisterConsumer<PublishMessageToDeviceConsumer>();
        services.RegisterConsumer<CreateSubscriptionConsumer>();
        services.RegisterConsumer<BrokerAccessConsumer>();
        services.RegisterConsumer<TopicConsumer>();
        services.RegisterConsumer<ChangeTopicConsumer>();
        services.RegisterConsumer<MessageReceivedConsumer>();

        services.RegisterConsumer<ClientConnectedLogHandler>();
        services.RegisterConsumer<ClientDisconnectedLogHandler>();
        services.RegisterConsumer<ClientReconnectingLogHandler>();
        services.RegisterConsumer<MessageIgnoredLogHandler>();

        return services;
    }
}
