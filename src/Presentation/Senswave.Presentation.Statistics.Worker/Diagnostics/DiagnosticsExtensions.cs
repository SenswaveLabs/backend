using OpenTelemetry.Metrics;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;

namespace Senswave.Presentation.Statistics.Worker.Diagnostics;

public static class DiagnosticsExtensions
{
    public static IServiceCollection AddDiagnostics(this IServiceCollection services, IConfiguration configuration)
    {
        var options = services.AddOpenTelemetryBase(configuration);

        if (!options.Enabled)
            return services;

        services.AddOpenTelemetry()
            .WithMetrics(x =>
            {
                var metrics = options.Metrics;

                if (metrics.Runtime)
                    x.AddRuntimeInstrumentation();

                if (metrics.Process)
                    x.AddProcessInstrumentation();

                x.AddMeter([.. metrics.SenswaveMeterNames()]);
                x.AddOtlpExporter();
            });

        return services;
    }
}
