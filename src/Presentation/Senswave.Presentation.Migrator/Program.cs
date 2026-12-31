using Senswave.Infrastructure.Persistence;
using Senswave.Presentation.Migrator;
using Senswave.Presentation.Migrator.Diagnostics;
using System.Diagnostics;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddDiagnostics(builder.Configuration);

// The host starts the telemetry, and its dispose sends what is left before the program ends.
using var host = builder.Build();
await host.StartAsync();

var options = builder.Configuration.GetRequiredSection(PostgreSqlOptions.SectionName).Get<PostgreSqlOptions>()!;
var logger = host.Services.GetRequiredService<ILogger<DatabaseMigrator>>();

using var activity = DiagnosticsExtensions.ActivitySource.StartActivity("DATABASE /migrate");

try
{
    await new DatabaseMigrator(options, logger).Migrate();
    return 0;
}
catch (Exception exception)
{
    activity?.SetStatus(ActivityStatusCode.Error, exception.Message);
    logger.LogCritical(exception, "The migrator stopped with an error.");
    return 1;
}
