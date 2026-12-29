using MailKit;
using MassTransit.Logging;
using MassTransit.Monitoring;
using Npgsql;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Senswave.DataSources.Api;
using Senswave.Infrastructure;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using Senswave.Infrastructure.Web.Diagnostics;
using Senswave.Infrastructure.Web.Diagnostics.Health;
using Senswave.LiveUpdates.Api;
using Senswave.Users.Api;

namespace Senswave.Api.Diagnostics;

public static class DiagnosticsExtensions
{
    public static IServiceCollection AddDiagnostics(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealth(configuration);
        services.AddScoped<DiagnosticsMiddleware>();
        services.AddScoped<CurrentUserMiddleware>();

        var options = services.AddOpenTelemetryBase(configuration);

        if (!options.Enabled)
            return services;

        services.AddOpenTelemetry()
            .WithTracing(x => x
                .SetSampler(new ParentBasedSampler(new TraceIdRatioBasedSampler(options.TraceSampleRatio)))
                .AddSource(InfrastructureModule.DefaultListenerName)
                .AddSource(DataSourcesModule.DefaultListenerName)
                .AddSource(LiveUpdatesModule.DefaultListenerName)
                .AddSource(UsersModule.DefaultListenerName)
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

                    x.EnrichWithHttpResponse = (activity, response) =>
                    {
                        if (activity.GetTagItem("http.route") is string route &&
                            activity.DisplayName == response.HttpContext.Request.Method.ToUpperInvariant())
                        {
                            activity.DisplayName = $"{response.HttpContext.Request.Method.ToUpperInvariant()} {route}";
                        }
                    };
                })
                .AddHttpClientInstrumentation()
                .AddEntityFrameworkCoreInstrumentation()
                .AddSqlClientInstrumentation()
                .AddNpgsql()
                .AddOtlpExporter()
            ).WithMetrics(x =>
            {
                var metrics = options.Metrics;

                if (metrics.Npgsql)
                    x.AddNpgsqlInstrumentation();

                if (metrics.AspNetCore)
                    x.AddAspNetCoreInstrumentation();

                if (metrics.HttpClient)
                    x.AddHttpClientInstrumentation();

                if (metrics.SqlClient)
                    x.AddSqlClientInstrumentation();

                if (metrics.Runtime)
                    x.AddRuntimeInstrumentation();

                if (metrics.Process)
                    x.AddProcessInstrumentation();

                if (metrics.Smtp)
                    x.AddMeter(Telemetry.SmtpClient.MeterName);

                if (metrics.MassTransit)
                    x.AddMeter(InstrumentationOptions.MeterName);

                x.AddMeter([.. metrics.SenswaveMeterNames()]);
                x.AddOtlpExporter();
            });

        return services;
    }
}
