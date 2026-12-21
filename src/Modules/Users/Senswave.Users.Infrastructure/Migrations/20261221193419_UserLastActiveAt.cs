using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.Users.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UserLastActiveAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastActiveAtUtc",
                schema: "Users",
                table: "AspNetUsers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "Users_LastActiveAtUtc",
                schema: "Users",
                table: "AspNetUsers",
                column: "LastActiveAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "Users_LastActiveAtUtc",
                schema: "Users",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastActiveAtUtc",
                schema: "Users",
                table: "AspNetUsers");
        }
    }
}
