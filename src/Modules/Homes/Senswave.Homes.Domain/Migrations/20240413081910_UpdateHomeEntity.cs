using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Homes.Domain.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHomeEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Theme",
                schema: "Homes",
                table: "Homes");

            migrationBuilder.RenameColumn(
                name: "DefaultBrokerConnectionFk",
                schema: "Homes",
                table: "Homes",
                newName: "DefaultBrokerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DefaultBrokerId",
                schema: "Homes",
                table: "Homes",
                newName: "DefaultBrokerConnectionFk");

            migrationBuilder.AddColumn<int>(
                name: "Theme",
                schema: "Homes",
                table: "Homes",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
