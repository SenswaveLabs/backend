using Microsoft.Extensions.DependencyInjection.Extensions;
using Senswave.Automations.Infrastructure;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using Senswave.Infrastructure.Persistence;
using Senswave.Presentation.Statistics.Worker.Diagnostics;
using Senswave.Presentation.Statistics.Worker.Statistics;
using Senswave.Users.Infrastructure;
using Serilog;

// Reads counts from the database for the gauges of every module. It must run as one instance:
// two instances would report every count twice. It has no HTTP server.
var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<PostgreSqlOptions>(builder.Configuration.GetSection(PostgreSqlOptions.SectionName));
builder.Services.TryAddSingleton(TimeProvider.System);

builder.Services.AddDiagnostics(builder.Configuration);

builder.Services.AddDbContext<UsersContext>();
builder.Services.AddDbContext<DevicesContext>();
builder.Services.AddDbContext<HomesContext>();
builder.Services.AddDbContext<AutomationsContext>();
builder.Services.AddDbContext<DataSourcesContext>();
builder.Services.AddSingleton<StatisticsMetrics>();
builder.Services.AddHostedService<StatisticsWorker>();

builder.Services.AddSerilog(configuration =>
{
    configuration.ReadFrom.Configuration(builder.Configuration);

    var otel = builder.Configuration
        .GetSection(OpenTelemetryOptions.SectionName)
        .Get<OpenTelemetryOptions>();

    if (otel?.Enabled == true)
    {
        var url = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];

        if (string.IsNullOrEmpty(url))
            throw new InvalidOperationException("Invalid url for OpenTelemetry");

        configuration.WriteTo.OpenTelemetry(opts =>
        {
            opts.Endpoint = url;
            opts.ResourceAttributes = new Dictionary<string, object>
            {
                ["service.name"] = builder.Configuration["OTEL_SERVICE_NAME"]!
            };
        });
    }
});

builder.Build().Run();
