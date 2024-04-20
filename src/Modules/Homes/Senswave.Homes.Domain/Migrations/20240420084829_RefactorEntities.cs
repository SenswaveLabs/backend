using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Homes.Domain.Migrations
{
    /// <inheritdoc />
    public partial class RefactorEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Homes_Locations_LocationId",
                schema: "Homes",
                table: "Homes");

            migrationBuilder.DropIndex(
                name: "IX_Homes_LocationId",
                schema: "Homes",
                table: "Homes");

            migrationBuilder.DropColumn(
                name: "LocationId",
                schema: "Homes",
                table: "Homes");

            migrationBuilder.AddColumn<Guid>(
                name: "HomeId",
                schema: "Homes",
                table: "Locations",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Locations_HomeId",
                schema: "Homes",
                table: "Locations",
                column: "HomeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Homes_HomeId",
                schema: "Homes",
                table: "Locations",
                column: "HomeId",
                principalSchema: "Homes",
                principalTable: "Homes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Homes_HomeId",
                schema: "Homes",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_HomeId",
                schema: "Homes",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "HomeId",
                schema: "Homes",
                table: "Locations");

            migrationBuilder.AddColumn<Guid>(
                name: "LocationId",
                schema: "Homes",
                table: "Homes",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Homes_LocationId",
                schema: "Homes",
                table: "Homes",
                column: "LocationId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Homes_Locations_LocationId",
                schema: "Homes",
                table: "Homes",
                column: "LocationId",
                principalSchema: "Homes",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
