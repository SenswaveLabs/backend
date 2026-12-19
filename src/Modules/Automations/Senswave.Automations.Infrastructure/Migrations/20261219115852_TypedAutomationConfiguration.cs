using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Automations.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TypedAutomationConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Stored conditions and results use the old untyped format and cannot be converted.
            // Automations were not released yet, so the data is removed; conditions and results cascade.
            migrationBuilder.Sql("DELETE FROM \"Automations\".\"Automations\";");
            migrationBuilder.Sql("DELETE FROM \"Automations\".\"HomeReferences\";");

            migrationBuilder.DropColumn(
                name: "ValueToSend",
                schema: "Automations",
                table: "AutomationResults");

            migrationBuilder.RenameColumn(
                name: "ConditionType",
                schema: "Automations",
                table: "AutomationConditions",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "ConditionConfiguration",
                schema: "Automations",
                table: "AutomationConditions",
                newName: "Configuration");

            migrationBuilder.AlterColumn<Guid>(
                name: "OperationId",
                schema: "Automations",
                table: "AutomationResults",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "Configuration",
                schema: "Automations",
                table: "AutomationResults",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                schema: "Automations",
                table: "AutomationResults",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Configuration",
                schema: "Automations",
                table: "AutomationResults");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Automations",
                table: "AutomationResults");

            migrationBuilder.RenameColumn(
                name: "Type",
                schema: "Automations",
                table: "AutomationConditions",
                newName: "ConditionType");

            migrationBuilder.RenameColumn(
                name: "Configuration",
                schema: "Automations",
                table: "AutomationConditions",
                newName: "ConditionConfiguration");

            migrationBuilder.AlterColumn<Guid>(
                name: "OperationId",
                schema: "Automations",
                table: "AutomationResults",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ValueToSend",
                schema: "Automations",
                table: "AutomationResults",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: false,
                defaultValue: "");
        }
    }
}
