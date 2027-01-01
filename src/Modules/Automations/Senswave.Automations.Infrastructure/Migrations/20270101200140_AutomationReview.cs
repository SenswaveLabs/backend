using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Automations.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AutomationReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string[]>(
                name: "ReviewDeletedOperations",
                schema: "Automations",
                table: "Automations",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.AddColumn<int>(
                name: "ReviewType",
                schema: "Automations",
                table: "Automations",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReviewDeletedOperations",
                schema: "Automations",
                table: "Automations");

            migrationBuilder.DropColumn(
                name: "ReviewType",
                schema: "Automations",
                table: "Automations");
        }
    }
}
