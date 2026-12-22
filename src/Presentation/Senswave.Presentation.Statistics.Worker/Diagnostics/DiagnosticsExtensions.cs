using OpenTelemetry.Metrics;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using Senswave.Infrastructure.Web.Diagnostics.Health;

namespace Senswave.Presentation.Statistics.Worker.Diagnostics;

public static class DiagnosticsExtensions
{
    public static IServiceCollection AddDiagnostics(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealth(configuration);

        var options = services.AddOpenTelemetryBase(configuration);

        if (!options.Enabled)
            return services;

        services.AddOpenTelemetry()
            .WithMetrics(x => x
                .AddRuntimeInstrumentation()
                .AddProcessInstrumentation()
                .AddMeter(SenswaveMeters.All)
                .AddOtlpExporter()
            );

        return services;
    }
}
