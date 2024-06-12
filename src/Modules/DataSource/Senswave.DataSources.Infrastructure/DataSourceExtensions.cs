using MassTransit.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Connection.Repositories;
using Senswave.DataSources.Infrastructure.Brokers.Consumers;
using Senswave.DataSources.Infrastructure.Brokers.Repositories;
using Senswave.DataSources.Infrastructure.Connection.Repositories;

namespace Senswave.DataSources.Infrastructure;

public static class DataSourceExtensions
{
    public static IServiceCollection AddDataSourcesInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<DataSourceContext>();

        services.AddScoped<IBrokerRepository, BrokerRepository>();
        services.AddScoped<ISubscribtionRepository, SubscribtionRepository>();
        services.AddScoped<IEventConsumerRepository, EventConsumerRespository>();

        services.RegisterConsumer<PublishMessageConsumer>();
        services.RegisterConsumer<CreateSubscriptionConsumer>();
        services.RegisterConsumer<BrokerAccessConsumer>();
        services.RegisterConsumer<TopicConsumer>();
        services.RegisterConsumer<ChangeTopicConsumer>();

        services.AddScoped<IConnectionRepository, ConnectionRepository>();
        services.AddScoped<IConnectionHostingRepository, ConnectionHostingRepository>();

        return services;
    }
}
