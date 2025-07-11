namespace Senswave.Api.Diagnostics;

public static class DiagnosticsExtensions
{
    public static IServiceCollection AddDiagnostics(this IServiceCollection services)
    {
        services.AddScoped<DiagnosticsMiddleware>();

        return services;
    }

    public static IApplicationBuilder UseDiagnostics(this IApplicationBuilder app)
    {
        app.UseMiddleware<DiagnosticsMiddleware>();

        return app;
    }
}
