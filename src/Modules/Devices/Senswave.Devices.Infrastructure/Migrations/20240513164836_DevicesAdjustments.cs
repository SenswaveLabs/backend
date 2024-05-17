using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Devices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DevicesAdjustments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataReferenceId",
                schema: "Devices",
                table: "Operations");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                schema: "Devices",
                table: "Operations",
                newName: "DeviceId");

            migrationBuilder.RenameColumn(
                name: "HomeId",
                schema: "Devices",
                table: "Operations",
                newName: "DataSourceReferenceId");

            migrationBuilder.RenameColumn(
                name: "RoomId",
                schema: "Devices",
                table: "Devices",
                newName: "RoomReferenceId");

            migrationBuilder.RenameColumn(
                name: "HomeId",
                schema: "Devices",
                table: "Devices",
                newName: "HomeReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_DeviceId",
                schema: "Devices",
                table: "Operations",
                column: "DeviceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_Devices_DeviceId",
                schema: "Devices",
                table: "Operations",
                column: "DeviceId",
                principalSchema: "Devices",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Operations_Devices_DeviceId",
                schema: "Devices",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_DeviceId",
                schema: "Devices",
                table: "Operations");

            migrationBuilder.RenameColumn(
                name: "DeviceId",
                schema: "Devices",
                table: "Operations",
                newName: "OwnerId");

            migrationBuilder.RenameColumn(
                name: "DataSourceReferenceId",
                schema: "Devices",
                table: "Operations",
                newName: "HomeId");

            migrationBuilder.RenameColumn(
                name: "RoomReferenceId",
                schema: "Devices",
                table: "Devices",
                newName: "RoomId");

            migrationBuilder.RenameColumn(
                name: "HomeReferenceId",
                schema: "Devices",
                table: "Devices",
                newName: "HomeId");

            migrationBuilder.AddColumn<Guid>(
                name: "DataReferenceId",
                schema: "Devices",
                table: "Operations",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
