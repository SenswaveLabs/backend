using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Users.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Before this migration the API wrote these roles when it started, so most databases have them.
            // uuidv7() needs PostgreSQL 18.
            migrationBuilder.Sql("""
                INSERT INTO "Users"."AspNetRoles" ("Id", "Name", "NormalizedName", "ConcurrencyStamp")
                SELECT uuidv7(), r."Name", r."NormalizedName", gen_random_uuid()::text
                FROM (VALUES
                    ('admin', 'SYSTEM ADMINISTRATOR'),
                    ('user', 'APPLICATION USER')
                ) AS r ("Name", "NormalizedName")
                WHERE NOT EXISTS (
                    SELECT 1 FROM "Users"."AspNetRoles" x WHERE x."NormalizedName" = r."NormalizedName"
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Users can have these roles, so they are kept.
        }
    }
}
