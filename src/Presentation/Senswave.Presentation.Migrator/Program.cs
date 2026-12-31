using Senswave.Infrastructure.Persistence;
using Senswave.Presentation.Migrator;

using var host = Host.CreateApplicationBuilder(args).Build();

var options = host.Services.GetRequiredService<IConfiguration>()
    .GetRequiredSection(PostgreSqlOptions.SectionName)
    .Get<PostgreSqlOptions>()!;
var logger = host.Services.GetRequiredService<ILogger<DatabaseMigrator>>();

try
{
    await new DatabaseMigrator(options, logger).Migrate();
    return 0;
}
catch (Exception exception)
{
    logger.LogCritical(exception, "The migrator stopped with an error.");
    return 1;
}
