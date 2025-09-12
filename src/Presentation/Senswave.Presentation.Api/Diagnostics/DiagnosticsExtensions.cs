using Senswave.Api.Diagnostics.OpenTelemetry;

namespace Senswave.Api.Diagnostics;

public static class DiagnosticsExtensions
{
    public static IServiceCollection AddDiagnostics(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenTelemetry(configuration);
        services.AddScoped<DiagnosticsMiddleware>();

        return services;
    }

    public static IApplicationBuilder UseDiagnostics(this IApplicationBuilder app)
    {
        app.UseMiddleware<DiagnosticsMiddleware>();

        return app;
    }
}
