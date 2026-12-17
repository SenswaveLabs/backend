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
            migrationBuilder.AddColumn<string>(
                name: "ReviewDescription",
                schema: "Automations",
                table: "Automations",
                type: "character varying(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReviewType",
                schema: "Automations",
                table: "Automations",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "None");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReviewDescription",
                schema: "Automations",
                table: "Automations");

            migrationBuilder.DropColumn(
                name: "ReviewType",
                schema: "Automations",
                table: "Automations");
        }
    }
}
