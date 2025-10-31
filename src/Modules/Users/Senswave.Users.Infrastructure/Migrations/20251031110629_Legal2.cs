using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Users.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Legal2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MarkdownContent",
                schema: "Users",
                table: "TermsAndConditions",
                newName: "Summary");

            migrationBuilder.RenameColumn(
                name: "MarkdownContent",
                schema: "Users",
                table: "PrivacyPolicies",
                newName: "Summary");

            migrationBuilder.AddColumn<string>(
                name: "Content",
                schema: "Users",
                table: "TermsAndConditions",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Content",
                schema: "Users",
                table: "PrivacyPolicies",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Content",
                schema: "Users",
                table: "TermsAndConditions");

            migrationBuilder.DropColumn(
                name: "Content",
                schema: "Users",
                table: "PrivacyPolicies");

            migrationBuilder.RenameColumn(
                name: "Summary",
                schema: "Users",
                table: "TermsAndConditions",
                newName: "MarkdownContent");

            migrationBuilder.RenameColumn(
                name: "Summary",
                schema: "Users",
                table: "PrivacyPolicies",
                newName: "MarkdownContent");
        }
    }
}
