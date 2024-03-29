using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.DataSource.Domain;
using Senswave.Infrastructure.Extensions;

namespace Senswave.DataSource.Application;

internal class DataSourceModule : IModule
{
    public string Name => "DataSource";

    public void Register(IServiceCollection services)
    {
        services.AddModulePostgresDbContext<DataSourceContext>();
    }

    public void Use(IApplicationBuilder app)
    {

    }
}
