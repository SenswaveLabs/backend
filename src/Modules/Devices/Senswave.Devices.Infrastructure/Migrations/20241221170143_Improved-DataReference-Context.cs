using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Devices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ImprovedDataReferenceContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Widgets_Dashboards_DashboardId",
                schema: "Devices",
                table: "Widgets");

            migrationBuilder.RenameColumn(
                name: "DataSourceReferenceId",
                schema: "Devices",
                table: "Operations",
                newName: "DataReferenceId");

            migrationBuilder.CreateTable(
                name: "DataReferences",
                schema: "Devices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataSourceDataReferenceId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataReferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataReferences_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalSchema: "Devices",
                        principalTable: "Devices",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Operations_DataReferenceId",
                schema: "Devices",
                table: "Operations",
                column: "DataReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_DataReferences_DataSourceDataReferenceId",
                schema: "Devices",
                table: "DataReferences",
                column: "DataSourceDataReferenceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DataReferences_DeviceId",
                schema: "Devices",
                table: "DataReferences",
                column: "DeviceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_DataReferences_DataReferenceId",
                schema: "Devices",
                table: "Operations",
                column: "DataReferenceId",
                principalSchema: "Devices",
                principalTable: "DataReferences",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Widgets_Dashboards_DashboardId",
                schema: "Devices",
                table: "Widgets",
                column: "DashboardId",
                principalSchema: "Devices",
                principalTable: "Dashboards",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Operations_DataReferences_DataReferenceId",
                schema: "Devices",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_Widgets_Dashboards_DashboardId",
                schema: "Devices",
                table: "Widgets");

            migrationBuilder.DropTable(
                name: "DataReferences",
                schema: "Devices");

            migrationBuilder.DropIndex(
                name: "IX_Operations_DataReferenceId",
                schema: "Devices",
                table: "Operations");

            migrationBuilder.RenameColumn(
                name: "DataReferenceId",
                schema: "Devices",
                table: "Operations",
                newName: "DataSourceReferenceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Widgets_Dashboards_DashboardId",
                schema: "Devices",
                table: "Widgets",
                column: "DashboardId",
                principalSchema: "Devices",
                principalTable: "Dashboards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
