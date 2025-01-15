using Senswave.Abstractions.Modules;
using System.Reflection;
using Senswave.Infrastructure.Module;
using Senswave.Infrastructure;
using Senswave.Users.Api;
using Senswave.LiveUpdates.Api;
using Senswave.Infrastructure.Middlewares;
using Senswave.Infrastructure.Endpoints;
using Senswave.Abstractions.Endpoints;
using Asp.Versioning;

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
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1);
            options.ReportApiVersions = true;
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ApiVersionReader = ApiVersionReader.Combine(
                new UrlSegmentApiVersionReader(),
                new HeaderApiVersionReader("X-Api-Version"));
        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'V";
            options.SubstituteApiVersionInUrl = true;
        });

        services.AddInfrastructure(_configuration);

        foreach (var module in _modules)
        {
            module.Register(services, _configuration);
        }
    }

    public void Configure(IApplicationBuilder app, IEnumerable<IEndpoint> minimalApiEndpoints, ILogger<Startup> logger)
    {
        logger.LogInformation("Modules: {modules}", string.Join(", ", _modules.Select(x => x.Name)));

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

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            var apiVersionSet = endpoints.NewApiVersionSet()
                .HasApiVersion(new ApiVersion(1))
                .ReportApiVersions()
                .Build();

            var defaultGroutBuilder = endpoints.MapGroup("/api/v{version:apiVersion}")
                .WithApiVersionSet(apiVersionSet);

            defaultGroutBuilder.MapMinimalApiEndpoints(minimalApiEndpoints);
            endpoints.UseAuthEndpoints();
            endpoints.UseLiveUpdates();
        });
    }
}

