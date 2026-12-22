using Microsoft.Extensions.DependencyInjection.Extensions;
using Senswave.Automations.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using Senswave.Infrastructure.Persistence;
using Senswave.Infrastructure.Web.Diagnostics.Health;
using Senswave.Presentation.Statistics.Worker.Diagnostics;
using Senswave.Users.Infrastructure;
using Serilog;

// Reads counts from the database for the gauges of every module. It must run as one instance:
// two instances would report every count twice.
var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<PostgreSqlOptions>(builder.Configuration.GetSection(PostgreSqlOptions.SectionName));
builder.Services.AddHealthChecks()
    .AddCheck<PostgresHealthCheck>("postgres");
builder.Services.TryAddSingleton(TimeProvider.System);

builder.Services.AddDiagnostics(builder.Configuration);

var metrics = builder.Configuration
    .GetSection(OpenTelemetryOptions.SectionName)
    .Get<OpenTelemetryOptions>()?.Metrics ?? new();

// A turned-off meter is not exported, so its counts are not read either.
if (metrics.Users)
    builder.Services.AddUsersStatistics();

if (metrics.Devices)
    builder.Services.AddDevicesStatistics();

if (metrics.Homes)
    builder.Services.AddHomesStatistics();

if (metrics.Automations)
    builder.Services.AddAutomationsStatistics();

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);

    var otel = context.Configuration
        .GetSection(OpenTelemetryOptions.SectionName)
        .Get<OpenTelemetryOptions>();

    if (otel?.Enabled == true)
    {
        var url = context.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];

        if (string.IsNullOrEmpty(url))
            throw new InvalidOperationException("Invalid url for OpenTelemetry");

        configuration.WriteTo.OpenTelemetry(opts =>
        {
            opts.Endpoint = url;
            opts.ResourceAttributes = new Dictionary<string, object>
            {
                ["service.name"] = context.Configuration["OTEL_SERVICE_NAME"]!
            };
        });
    }
});

var app = builder.Build();

app.UseMiddleware<HealthCheckMiddleware>();

app.Run();
