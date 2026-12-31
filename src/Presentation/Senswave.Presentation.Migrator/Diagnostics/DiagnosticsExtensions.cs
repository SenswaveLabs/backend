using Npgsql;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using Serilog;
using System.Diagnostics;

namespace Senswave.Presentation.Migrator.Diagnostics;

internal static class DiagnosticsExtensions
{
    public static readonly ActivitySource ActivitySource = new("Senswave.Migrator");

    public static void AddDiagnostics(this IServiceCollection services, IConfiguration configuration)
    {
        var options = services.AddOpenTelemetryBase(configuration);

        services.AddSerilog(logger =>
        {
            logger.ReadFrom.Configuration(configuration);

            if (options.Enabled)
            {
                logger.WriteTo.OpenTelemetry(sink =>
                {
                    sink.Endpoint = configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]!;
                    sink.ResourceAttributes = new Dictionary<string, object>
                    {
                        ["service.name"] = configuration["OTEL_SERVICE_NAME"]!
                    };
                });
            }
        });

        if (!options.Enabled)
            return;

        // The migrator runs rarely, so every trace is kept: TraceSampleRatio does not apply here.
        services.AddOpenTelemetry()
            .WithTracing(x => x
                .SetSampler(new AlwaysOnSampler())
                .AddSource(ActivitySource.Name)
                .AddNpgsql()
                .AddOtlpExporter())
            .WithMetrics(x =>
            {
                if (options.Metrics.Npgsql)
                    x.AddNpgsqlInstrumentation();

                if (options.Metrics.Runtime)
                    x.AddRuntimeInstrumentation();

                if (options.Metrics.Process)
                    x.AddProcessInstrumentation();

                x.AddOtlpExporter();
            });
    }
}
