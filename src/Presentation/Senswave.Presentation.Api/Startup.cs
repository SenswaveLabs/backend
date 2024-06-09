using FluentValidation;
using Senswave.Abstractions.Modules;
using System.Reflection;
using Senswave.Infrastructure.Module;
using Senswave.Infrastructure;
using Senswave.Api.Seed;

namespace Senswave.Api;

public class Startup
{
    private readonly IList<Assembly> _assemblies;
    private readonly IList<IModule> _modules;
    private readonly IConfiguration _configuration;
    private readonly bool _isProduction;

    public Startup(IConfiguration configuration)
    {
        _assemblies = ModuleLoader.LoadAssemblies();
        _modules = ModuleLoader.LoadModules(_assemblies);
        _configuration = configuration;

        _isProduction = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production";
    }

    public void ConfigureServices(IServiceCollection services)
    {
        var assembly = typeof(Program).Assembly;
        services.AddValidatorsFromAssembly(assembly);
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddInfrastructure(_configuration);

        foreach (var module in _modules)
        {
            module.Register(services, _configuration);
        }

        services.AddSeed(_configuration);

        if (_isProduction)
            return;
    }

    public void Configure(IApplicationBuilder app, ILogger<Startup> logger)
    {

        logger.LogInformation("Modules: {modules}", string.Join(", ", _modules.Select(x => x.Name)));
        app.UseInfrastructure();

        var modules = _modules.OrderBy(m => m.Name != "User").ToList();

        foreach (var module in modules)
        {
            module.Use(app);
        }

        _assemblies.Clear();
        _modules.Clear();

        if (_isProduction)
            return;

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapGet("/", context => context.Response.WriteAsync("Senswave API"));
        });
    }
}

