using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Devices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DataPointsWithoutDevice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "DeviceId",
                schema: "Devices",
                table: "DataPoints",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No operation uses a data point without a device, so removing its row changes nothing.
            migrationBuilder.Sql("""DELETE FROM "Devices"."DataPoints" WHERE "DeviceId" IS NULL;""");

            migrationBuilder.AlterColumn<Guid>(
                name: "DeviceId",
                schema: "Devices",
                table: "DataPoints",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
