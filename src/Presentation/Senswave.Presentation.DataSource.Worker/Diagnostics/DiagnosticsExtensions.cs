using MassTransit.Logging;
using MassTransit.Monitoring;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Senswave.DataSources.Domain.Diagnostics;
using Senswave.Infrastructure;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using Senswave.Infrastructure.Web.Diagnostics.Health;

namespace Senswave.Presentation.DataSource.Worker.Diagnostics;

public static class DiagnosticsExtensions
{
    public static IServiceCollection AddDiagnostics(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealth(configuration);

        var options = services.AddOpenTelemetryBase(configuration);

        if (!options.Enabled)
            return services;

        services.AddOpenTelemetry()
            .WithTracing(x => x
                .SetSampler(new ParentBasedSampler(new TraceIdRatioBasedSampler(options.TraceSampleRatio)))
                .AddSource(InfrastructureModule.DefaultListenerName)
                .AddSource(DataSourcesActivityProvider.DefaultListenerName)
                .AddSource(DiagnosticHeaders.DefaultListenerName)
                .AddEntityFrameworkCoreInstrumentation()
                .AddOtlpExporter()
            ).WithMetrics(x =>
            {
                var metrics = options.Metrics;

                if (metrics.Runtime)
                    x.AddRuntimeInstrumentation();

                if (metrics.Process)
                    x.AddProcessInstrumentation();

                if (metrics.MassTransit)
                    x.AddMeter(InstrumentationOptions.MeterName);

                x.AddMeter([.. metrics.SenswaveMeterNames()]);
                x.AddOtlpExporter();
            });

        return services;
    }
}
