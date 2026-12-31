using Senswave.TestInfrastructure.Fixtures.Database;

namespace Senswave.Presentation.Migrator.IntegrationTests;

/// <summary>One PostgreSQL server for the class. Each test uses its own database on it.</summary>
public class MigratorDatabaseFixture() : PostgreSqlContainerFixture("postgres");
