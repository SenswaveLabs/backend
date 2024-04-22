using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Devices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DevicesFixes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IconReference",
                schema: "Devices",
                table: "WidgetLayout",
                newName: "Icon");

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                schema: "Devices",
                table: "Dashboards",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerId",
                schema: "Devices",
                table: "Dashboards");

            migrationBuilder.RenameColumn(
                name: "Icon",
                schema: "Devices",
                table: "WidgetLayout",
                newName: "IconReference");
        }
    }
}
