using FluentValidation;
using Senswave.Abstractions.Modules;
using System.Reflection;
using Senswave.Infrastructure.Module;
using Senswave.Infrastructure;
using Senswave.Users.Api;
using Senswave.LiveUpdates.Api;
using Senswave.Infrastructure.Middlewares;
using System;

namespace Senswave.Api;

public class Startup
{
    private readonly IList<Assembly> _senswaveAssemblies;
    private readonly IList<ISenswaveModule> _modules;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public Startup(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _senswaveAssemblies = ModuleLoader.LoadAssemblies();
        _modules = ModuleLoader.LoadModules(_senswaveAssemblies);
        _configuration = configuration;
        _environment = environment;

        if (_modules.Count == 0)
            throw new InvalidDataException("Failed to load modules");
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
    }

    public void Configure(IApplicationBuilder app, ILogger<Startup> logger)
    {
        app.UseMiddleware<TimingMiddleware>();

        if (_environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();

            app.UseSwagger();
            app.UseSwaggerUI();
        }
        else
        {
            app.UseExceptionHandler();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        logger.LogInformation("Modules: {modules}", string.Join(", ", _modules.Select(x => x.Name)));

        var modules = _modules.OrderBy(m => m.Name != "User").ToList();

        foreach (var module in modules)
        {
            module.Use(app);
        }

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.UseAuthEndpoints();
            endpoints.UseLiveUpdates();
        });
    }
}

