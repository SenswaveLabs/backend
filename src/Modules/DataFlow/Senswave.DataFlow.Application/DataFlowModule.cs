using MassTransit.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.DataFlow.Domain.DataSourceClients.Consumers.DataSource;

namespace Senswave.DataFlow.Application;

public class DataFlowModule : IModule
{
    public string Name => "DataFlow";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        //services.RegisterConsumer<BrokerConnectionCreatedConsumer>();

        services.AddSignalR();
    }

    public void Use(IApplicationBuilder app)
    {
       
    }
}
