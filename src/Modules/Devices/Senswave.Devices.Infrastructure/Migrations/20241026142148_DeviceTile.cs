using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Devices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeviceTile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Devices_Operations_StateOperationId",
                schema: "Devices",
                table: "Devices");

            migrationBuilder.DropTable(
                name: "DeviceView",
                schema: "Devices");

            migrationBuilder.DropIndex(
                name: "IX_Devices_StateOperationId",
                schema: "Devices",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "StateOperationId",
                schema: "Devices",
                table: "Devices");

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                schema: "Devices",
                table: "Devices",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "Devices",
                table: "Devices",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "DeviceTiles",
                schema: "Devices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    OperationId = table.Column<Guid>(type: "uuid", nullable: true),
                    Configuration = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceTiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceTiles_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalSchema: "Devices",
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeviceTiles_Operations_OperationId",
                        column: x => x.OperationId,
                        principalSchema: "Devices",
                        principalTable: "Operations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeviceTiles_DeviceId",
                schema: "Devices",
                table: "DeviceTiles",
                column: "DeviceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeviceTiles_OperationId",
                schema: "Devices",
                table: "DeviceTiles",
                column: "OperationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeviceTiles",
                schema: "Devices");

            migrationBuilder.DropColumn(
                name: "Icon",
                schema: "Devices",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "Devices",
                table: "Devices");

            migrationBuilder.AddColumn<Guid>(
                name: "StateOperationId",
                schema: "Devices",
                table: "Devices",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DeviceView",
                schema: "Devices",
                columns: table => new
                {
                    DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                    Icon = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceView", x => x.DeviceId);
                    table.ForeignKey(
                        name: "FK_DeviceView_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalSchema: "Devices",
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Devices_StateOperationId",
                schema: "Devices",
                table: "Devices",
                column: "StateOperationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_Operations_StateOperationId",
                schema: "Devices",
                table: "Devices",
                column: "StateOperationId",
                principalSchema: "Devices",
                principalTable: "Operations",
                principalColumn: "Id");
        }
    }
}
