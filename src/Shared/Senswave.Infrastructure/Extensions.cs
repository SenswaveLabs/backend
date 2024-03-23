using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Senswave.Abstractions.Cache;
using Senswave.Abstractions.Messaging;
using Senswave.Infrastructure.Behaviors;
using Senswave.Infrastructure.Cache;
using Senswave.Infrastructure.Messaging;
using Senswave.Infrastructure.Middlewares;

namespace Senswave.Infrastructure;

public static class Extensions
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(swagger =>
        {
            swagger.CustomSchemaIds(x => x.FullName);
            swagger.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Modular API",
                Version = "v1"
            });
        });

        services.AddProblemDetails();


        /* Config per module 
        services.AddDbContext<ApplicationDbContext>(options
            => options.UseNpgsql(builder.Configuration.GetConnectionString("Database")));

        services.Services.AddValidatorsFromAssembly(assembly); 
        
        */

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddTransient<TimingMiddleware>();

        services.AddDistributedMemoryCache();
        //TODO: Implementation with redis Cache
        services.AddSingleton<ICacheService, InMemoryCacheService>();
        
        var infrastructureAssembly = typeof(GlobalExceptionHandler).Assembly;

        services.AddMediatR(config => config.RegisterServicesFromAssembly(infrastructureAssembly));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        services.Configure<MessageBrokerOptions>(configuration.GetSection(MessageBrokerOptions.SectionName));

        services.AddMassTransit(bus => {

            bus.SetKebabCaseEndpointNameFormatter();

            bus.UsingRabbitMq((context, config) => {

                var options = context.GetRequiredService<IOptions<MessageBrokerOptions>>().Value;

                config.Host(new Uri(options.Host), host =>
                {
                    host.Username(options.Username);
                    host.Password(options.Password);
                });
            });
        });

        services.AddTransient<IMessageBus, MessageBus>();

        // TODO: Data Transfer
        // builder.Services.AddSignalR();
    }

    public static void UseInfrastructure(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        
        app.UseHttpsRedirection();
    }
}
