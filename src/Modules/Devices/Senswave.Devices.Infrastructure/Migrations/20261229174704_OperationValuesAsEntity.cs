using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Senswave.Devices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class OperationValuesAsEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OperationValues",
                schema: "Devices",
                table: "OperationValues");

            // PostgreSQL has no cast from integer to uuid, so every value gets a new id.
            // uuidv7() needs PostgreSQL 18.
            migrationBuilder.Sql("""
                ALTER TABLE "Devices"."OperationValues" ALTER COLUMN "Id" DROP IDENTITY;
                ALTER TABLE "Devices"."OperationValues" ALTER COLUMN "Id" TYPE uuid USING uuidv7();
                """);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                schema: "Devices",
                table: "OperationValues",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                schema: "Devices",
                table: "OperationValues",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.Sql("""
                UPDATE "Devices"."OperationValues"
                SET "CreatedAtUtc" = "ProcessedAtUtc", "UpdatedAtUtc" = "ProcessedAtUtc";
                """);

            migrationBuilder.AddPrimaryKey(
                name: "PK_OperationValues",
                schema: "Devices",
                table: "OperationValues",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_OperationValues_OperationId_ProcessedAtUtc_Id",
                schema: "Devices",
                table: "OperationValues",
                columns: new[] { "OperationId", "ProcessedAtUtc", "Id" },
                descending: new[] { false, true, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OperationValues",
                schema: "Devices",
                table: "OperationValues");

            migrationBuilder.DropIndex(
                name: "IX_OperationValues_OperationId_ProcessedAtUtc_Id",
                schema: "Devices",
                table: "OperationValues");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                schema: "Devices",
                table: "OperationValues");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                schema: "Devices",
                table: "OperationValues");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "Devices",
                table: "OperationValues");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "Devices",
                table: "OperationValues",
                type: "integer",
                nullable: false)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_OperationValues",
                schema: "Devices",
                table: "OperationValues",
                columns: new[] { "OperationId", "Id" });
        }
    }
}
