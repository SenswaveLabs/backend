using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Automations.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AutomationTriggers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Dropped and added, not renamed: the connector values must not become run counts.
            migrationBuilder.DropColumn(
                name: "ConditionsConnector",
                schema: "Automations",
                table: "Automations");

            migrationBuilder.AddColumn<int>(
                name: "RunsToday",
                schema: "Automations",
                table: "Automations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "RunsDayUtc",
                schema: "Automations",
                table: "HomeReferences",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RunsToday",
                schema: "Automations",
                table: "HomeReferences",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastTriggeredAtUtc",
                schema: "Automations",
                table: "Automations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "RunsDayUtc",
                schema: "Automations",
                table: "Automations",
                type: "date",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AutomationTriggers",
                schema: "Automations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AutomationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    OperationId = table.Column<Guid>(type: "uuid", nullable: true),
                    Configuration = table.Column<string>(type: "text", nullable: false),
                    LastValue = table.Column<string>(type: "text", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutomationTriggers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AutomationTriggers_Automations_AutomationId",
                        column: x => x.AutomationId,
                        principalSchema: "Automations",
                        principalTable: "Automations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UX_AutomationTrigger_Automation_Operation",
                schema: "Automations",
                table: "AutomationTriggers",
                columns: new[] { "AutomationId", "OperationId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AutomationTriggers",
                schema: "Automations");

            migrationBuilder.DropColumn(
                name: "RunsDayUtc",
                schema: "Automations",
                table: "HomeReferences");

            migrationBuilder.DropColumn(
                name: "RunsToday",
                schema: "Automations",
                table: "HomeReferences");

            migrationBuilder.DropColumn(
                name: "LastTriggeredAtUtc",
                schema: "Automations",
                table: "Automations");

            migrationBuilder.DropColumn(
                name: "RunsDayUtc",
                schema: "Automations",
                table: "Automations");

            migrationBuilder.DropColumn(
                name: "RunsToday",
                schema: "Automations",
                table: "Automations");

            // 1 is And in the old connector enum; 0 was Empty, which the old code rejected.
            migrationBuilder.AddColumn<int>(
                name: "ConditionsConnector",
                schema: "Automations",
                table: "Automations",
                type: "integer",
                nullable: false,
                defaultValue: 1);
        }
    }
}
