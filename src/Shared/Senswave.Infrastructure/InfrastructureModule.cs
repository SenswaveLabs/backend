using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Senswave.Abstractions.Cache;
using Senswave.Abstractions.Contexts;
using Senswave.Infrastructure.Behaviors;
using Senswave.Infrastructure.Cache;
using Senswave.Infrastructure.Contexts;
using Senswave.Infrastructure.Messaging.Extensions;
using Senswave.Infrastructure.Middlewares;
using Senswave.Infrastructure.Persistence;

namespace Senswave.Infrastructure;

public static class InfrastructureModule
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddScoped<TimingMiddleware>();

        services.AddOptions();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(option =>
        {
            option.CustomSchemaIds(x => x.FullName);
            option.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Modular API",
                Version = "v1"
            });
            option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description =
                     "JWT Authorization header using the Bearer scheme. \r\n\r\n " +
                     "Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\n" +
                     "Example: \"Bearer 12345abcdef\"",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });
            option.AddSecurityRequirement(new OpenApiSecurityRequirement()
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header,
                    },
                    new List<string>()
                }
            });
        });

        services.AddProblemDetails();

        services.Configure<PostgreSqlOptions>(configuration.GetSection(PostgreSqlOptions.SectionName));
        services.AddTransient<DatabaseContextInitializer>();

        services.AddDistributedMemoryCache();
        services.AddSingleton<ICacheService, InMemoryCacheService>();

        services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(GlobalExceptionHandler).Assembly));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        services.AddMessaging(configuration);

        services.AddControllers();

        services.AddHttpContextAccessor();
        services.AddScoped<IRequestContext, UserRequestContext>();
    }

    public static void UseInfrastructure(this IApplicationBuilder app, IWebHostEnvironment environment)
    {
        app.UseExceptionHandler();
        app.UseMiddleware<TimingMiddleware>();

        if (environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
    }
}
