using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Devices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EnforceDevicePresence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Devices created before presence existed have no presence row. Every device now needs one,
            // so they get the default presence (Type 1 = DevicePresenceType.Default, no operation).
            // uuidv7() needs PostgreSQL 18.
            migrationBuilder.Sql("""
                INSERT INTO "Devices"."DevicePresence" ("Id", "Type", "DeviceId", "OperationId", "CreatedAtUtc", "UpdatedAtUtc")
                SELECT uuidv7(), 1, d."Id", NULL, now(), now()
                FROM "Devices"."Devices" d
                WHERE NOT EXISTS (
                    SELECT 1 FROM "Devices"."DevicePresence" p WHERE p."DeviceId" = d."Id"
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The added rows cannot be told apart from rows users created, so they are kept.
        }
    }
}
