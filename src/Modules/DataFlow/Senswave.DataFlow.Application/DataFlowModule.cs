using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;

namespace Senswave.DataFlow.Application;

public class DataFlowModule : IModule
{
    public string Name => "DataFlow";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        
    }

    public void Use(IApplicationBuilder app)
    {
       
    }
}
