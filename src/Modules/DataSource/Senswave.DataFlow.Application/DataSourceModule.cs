using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.DataSource.Domain;
using Senswave.Infrastructure.Extensions;

namespace Senswave.DataSource.Application;

internal class DataSourceModule : IModule
{
    public string Name => "DataSource";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddModulePostgresDbContext<DataSourceContext>();

        var assembly = typeof(DataSourceContext).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
    }

    public void Use(IApplicationBuilder app)
    {

    }
}