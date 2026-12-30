using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Devices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DataPoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Devices"."Operations" DROP CONSTRAINT "FK_Operations_DataReferences_DataReferenceId";

                -- The id of the subscription becomes the only id of a data point.
                UPDATE "Devices"."Operations" o
                SET "DataReferenceId" = r."DataSourceDataReferenceId"
                FROM "Devices"."DataReferences" r
                WHERE o."DataReferenceId" = r."Id";

                ALTER TABLE "Devices"."DataReferences" DROP CONSTRAINT "PK_DataReferences";
                DROP INDEX "Devices"."IX_DataReferences_DataSourceDataReferenceId";
                ALTER TABLE "Devices"."DataReferences" DROP COLUMN "Id";
                ALTER TABLE "Devices"."DataReferences" RENAME COLUMN "DataSourceDataReferenceId" TO "Id";
                ALTER TABLE "Devices"."DataReferences" RENAME CONSTRAINT "FK_DataReferences_Devices_DeviceId" TO "FK_DataPoints_Devices_DeviceId";
                ALTER INDEX "Devices"."IX_DataReferences_DeviceId" RENAME TO "IX_DataPoints_DeviceId";
                ALTER TABLE "Devices"."DataReferences" RENAME TO "DataPoints";
                ALTER TABLE "Devices"."DataPoints" ADD CONSTRAINT "PK_DataPoints" PRIMARY KEY ("Id");

                ALTER TABLE "Devices"."Operations" RENAME COLUMN "DataReferenceId" TO "DataPointId";
                ALTER INDEX "Devices"."IX_Operations_DataReferenceId" RENAME TO "IX_Operations_DataPointId";
                ALTER TABLE "Devices"."Operations" ADD CONSTRAINT "FK_Operations_DataPoints_DataPointId"
                    FOREIGN KEY ("DataPointId") REFERENCES "Devices"."DataPoints" ("Id") ON DELETE SET NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The old local ids are gone, so both columns get the id of the subscription.
            migrationBuilder.Sql("""
                ALTER TABLE "Devices"."Operations" DROP CONSTRAINT "FK_Operations_DataPoints_DataPointId";
                ALTER INDEX "Devices"."IX_Operations_DataPointId" RENAME TO "IX_Operations_DataReferenceId";
                ALTER TABLE "Devices"."Operations" RENAME COLUMN "DataPointId" TO "DataReferenceId";

                ALTER TABLE "Devices"."DataPoints" RENAME TO "DataReferences";
                ALTER TABLE "Devices"."DataReferences" RENAME CONSTRAINT "PK_DataPoints" TO "PK_DataReferences";
                ALTER TABLE "Devices"."DataReferences" RENAME CONSTRAINT "FK_DataPoints_Devices_DeviceId" TO "FK_DataReferences_Devices_DeviceId";
                ALTER INDEX "Devices"."IX_DataPoints_DeviceId" RENAME TO "IX_DataReferences_DeviceId";
                ALTER TABLE "Devices"."DataReferences" ADD COLUMN "DataSourceDataReferenceId" uuid;
                UPDATE "Devices"."DataReferences" SET "DataSourceDataReferenceId" = "Id";
                ALTER TABLE "Devices"."DataReferences" ALTER COLUMN "DataSourceDataReferenceId" SET NOT NULL;
                CREATE UNIQUE INDEX "IX_DataReferences_DataSourceDataReferenceId"
                    ON "Devices"."DataReferences" ("DataSourceDataReferenceId");

                ALTER TABLE "Devices"."Operations" ADD CONSTRAINT "FK_Operations_DataReferences_DataReferenceId"
                    FOREIGN KEY ("DataReferenceId") REFERENCES "Devices"."DataReferences" ("Id") ON DELETE CASCADE;
                """);
        }
    }
}
