using MassTransit.Logging;
using Npgsql;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Senswave.Infrastructure.Web.Diagnostics.OpenTelemetry;
using Senswave.LiveUpdates.Api;

namespace Senswave.Api.Diagnostics.OpenTelemetry;

public static class OpenTelemetryExtensions
{
    public static IServiceCollection AddOpenTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        using var scope = services.BuildServiceProvider().CreateScope();
        var logger = scope.ServiceProvider.GetService<ILogger<OpenTelemetryOptions>>()!;

        var options = services.AddOpenTelemetryBase(configuration);

        if (!options.Enabled)
        {
            logger.LogInformation("[Service: {service}] Opentelemetry monitoring is disabled.", options.ServiceName);
            return services;
        }

        services.AddOpenTelemetry()
            .ConfigureResource(x => x.AddService(options.ServiceName))
            .WithTracing(x => x
                .SetSampler(new AlwaysOnSampler())
                .AddSource(LiveUpdatesModule.TraceSourceName)
                .AddSource(DiagnosticHeaders.DefaultListenerName)
                .AddAspNetCoreInstrumentation(x =>
                {
                    x.Filter = (HttpContext httpContext) =>
                    {
                        if (httpContext.Request.Path.HasValue && httpContext.Request.Path.Value.Contains("swagger"))
                            return false;

                        return true;
                    };
                })
                .AddHttpClientInstrumentation()
                .AddEntityFrameworkCoreInstrumentation()
                .AddSqlClientInstrumentation()
                .AddNpgsql()
                .AddOtlpExporter());

        logger.LogInformation("[Service: {service}] Opentelemetry monitoring is enabled: {url}.", options.ServiceName, options.ExporterUrl);

        return services;
    }
}
