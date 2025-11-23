using MailKit;
using MassTransit.Logging;
using Npgsql;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Senswave.DataSources.Api;
using Senswave.Infrastructure;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using Senswave.LiveUpdates.Api;

namespace Senswave.Api.Diagnostics.OpenTelemetry;

public static class OpenTelemetryExtensions
{
    public static IServiceCollection AddOpenTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        using var scope = services.BuildServiceProvider().CreateScope();

        var options = services.AddOpenTelemetryBase(configuration);

        if (!options.Enabled)
            return services;

        services.AddOpenTelemetry()
            .WithTracing(x => x
                .SetSampler(new AlwaysOnSampler())
                .AddSource(InfrastructureModule.DefaultListenerName)
                .AddSource(DataSourcesModule.DefaultListenerName)
                .AddSource(LiveUpdatesModule.DefaultListenerName)
                .AddSource(DiagnosticHeaders.DefaultListenerName)
                .AddSource(Telemetry.SmtpClient.ActivitySourceName)
                .AddAspNetCoreInstrumentation(x =>
                {
                    x.Filter = httpContext =>
                    {
                        if (!httpContext.Request.Path.HasValue)
                            return true;

                        if (httpContext.Request.Path.Value.Contains("swagger"))
                            return false;

                        return true;
                    };
                })
                .AddHttpClientInstrumentation()
                .AddEntityFrameworkCoreInstrumentation()
                .AddSqlClientInstrumentation()
                .AddNpgsql()
                .AddOtlpExporter()
            ).WithMetrics(x => x
                .AddNpgsqlInstrumentation()
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddSqlClientInstrumentation()
                .AddRuntimeInstrumentation()
                .AddProcessInstrumentation()
                .AddMeter(Telemetry.SmtpClient.MeterName)
                .AddOtlpExporter()
            );

        return services;
    }
}
