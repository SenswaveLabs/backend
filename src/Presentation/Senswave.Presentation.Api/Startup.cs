using FluentValidation;
using Senswave.Abstractions.Modules;
using System.Reflection;
using Senswave.Infrastructure;
namespace Senswave.Api;

public class Startup
{
    private readonly IList<Assembly> _assemblies;
    private readonly IList<IModule> _modules;
    private readonly IConfiguration _configuration;

    public Startup(IConfiguration configuration)
    {
        _assemblies = [];
        _modules = [];
        _configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        var assembly = typeof(Program).Assembly;
        services.AddValidatorsFromAssembly(assembly);
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));

        services.AddInfrastructure(_configuration);

        foreach (var module in _modules)
        {
            module.Register(services);
        }
    }

    public void Configure(IApplicationBuilder app, ILogger<Startup> logger)
    {
        logger.LogInformation("Modules: {modules}", string.Join(", ", _modules.Select(x => x.Name)));
        app.UseInfrastructure();
        foreach (var module in _modules)
        {
            module.Use(app);
        }

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapGet("/", context => context.Response.WriteAsync("Senswave API"));
        });

        _assemblies.Clear();
        _modules.Clear();
    }
}
