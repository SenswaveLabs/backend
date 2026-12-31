using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Devices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DataPointConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataPoints_Devices_DeviceId",
                schema: "Devices",
                table: "DataPoints");

            migrationBuilder.AddForeignKey(
                name: "FK_DataPoints_Devices_DeviceId",
                schema: "Devices",
                table: "DataPoints",
                column: "DeviceId",
                principalSchema: "Devices",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            // An operation can use only a data point of its own device.
            migrationBuilder.Sql("""
                ALTER TABLE "Devices"."DataPoints" ADD CONSTRAINT "AK_DataPoints_Id_DeviceId" UNIQUE ("Id", "DeviceId");

                ALTER TABLE "Devices"."Operations" DROP CONSTRAINT "FK_Operations_DataPoints_DataPointId";
                ALTER TABLE "Devices"."Operations" ADD CONSTRAINT "FK_Operations_DataPoints_DataPointId"
                    FOREIGN KEY ("DataPointId", "DeviceId") REFERENCES "Devices"."DataPoints" ("Id", "DeviceId")
                    ON DELETE SET NULL ("DataPointId");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Devices"."Operations" DROP CONSTRAINT "FK_Operations_DataPoints_DataPointId";
                ALTER TABLE "Devices"."DataPoints" DROP CONSTRAINT "AK_DataPoints_Id_DeviceId";
                ALTER TABLE "Devices"."Operations" ADD CONSTRAINT "FK_Operations_DataPoints_DataPointId"
                    FOREIGN KEY ("DataPointId") REFERENCES "Devices"."DataPoints" ("Id") ON DELETE SET NULL;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_DataPoints_Devices_DeviceId",
                schema: "Devices",
                table: "DataPoints");

            migrationBuilder.AddForeignKey(
                name: "FK_DataPoints_Devices_DeviceId",
                schema: "Devices",
                table: "DataPoints",
                column: "DeviceId",
                principalSchema: "Devices",
                principalTable: "Devices",
                principalColumn: "Id");
        }
    }
}
