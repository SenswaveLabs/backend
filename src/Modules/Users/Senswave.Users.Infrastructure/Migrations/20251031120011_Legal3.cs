using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Users.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Legal3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EffectiveDate",
                schema: "Users",
                table: "TermsAndConditions");

            migrationBuilder.DropColumn(
                name: "EffectiveDate",
                schema: "Users",
                table: "PrivacyPolicies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveDate",
                schema: "Users",
                table: "TermsAndConditions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveDate",
                schema: "Users",
                table: "PrivacyPolicies",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
