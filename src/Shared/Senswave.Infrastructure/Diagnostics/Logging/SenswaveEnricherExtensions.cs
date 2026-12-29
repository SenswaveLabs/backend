using Serilog;
using Serilog.Configuration;

namespace Senswave.Infrastructure.Diagnostics.Logging;

public static class SenswaveEnricherExtensions
{
    public static LoggerConfiguration WithSenswave(this LoggerEnrichmentConfiguration enrich) =>
        enrich.With<SenswaveEnricher>();
}
