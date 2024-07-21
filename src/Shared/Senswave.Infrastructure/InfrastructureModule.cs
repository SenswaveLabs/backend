using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Senswave.Abstractions.Cache;
using Senswave.Abstractions.Contexts;
using Senswave.Abstractions.Messaging;
using Senswave.Infrastructure.Behaviors;
using Senswave.Infrastructure.Cache;
using Senswave.Infrastructure.Contexts;
using Senswave.Infrastructure.Messaging;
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

        services.AddDistributedMemoryCache();
        services.AddSingleton<ICacheService, InMemoryCacheService>();

        services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(GlobalExceptionHandler).Assembly));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        services.Configure<MessageBusOptions>(configuration.GetSection(MessageBusOptions.SectionName));
        services.AddMassTransit(bus =>
        {

            bus.SetKebabCaseEndpointNameFormatter();

            bus.UsingRabbitMq((context, config) =>
            {

                var options = context.GetRequiredService<IOptions<MessageBusOptions>>().Value;

                config.Host(new Uri(options.Host), host =>
                {
                    host.Username(options.Username);
                    host.Password(options.Password);
                });

                config.ConfigureEndpoints(context);
            });
        });
        services.AddScoped<IPublishMessageBus, PublishMessageBus>(); // TODO: This was transient
        services.AddSingleton<IMessageBus, MessageBus>();

        services.AddTransient<DatabaseContextInitializer>();

        services.AddControllers();

        services.AddHttpContextAccessor();
        services.AddTransient<IRequestContext, UserRequestContext>();
    }

    public static void UseInfrastructure(this IApplicationBuilder app)
    {
        app.UseExceptionHandler();
        app.UseMiddleware<TimingMiddleware>();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();
        app.UseRouting();
    }
}
