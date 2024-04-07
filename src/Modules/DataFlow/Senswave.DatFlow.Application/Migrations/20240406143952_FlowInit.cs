using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Senswave.DataFlow.Domain.Migrations
{
    /// <inheritdoc />
    public partial class FlowInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "DataFlow");

            migrationBuilder.CreateTable(
                name: "Subscribtions",
                schema: "DataFlow",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ControlId = table.Column<Guid>(type: "uuid", nullable: false),
                    BrokerId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscribtions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SubscribtionEvents",
                schema: "DataFlow",
                columns: table => new
                {
                    SubscribtionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Payload = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscribtionEvents", x => new { x.SubscribtionId, x.Id });
                    table.ForeignKey(
                        name: "FK_SubscribtionEvents_Subscribtions_SubscribtionId",
                        column: x => x.SubscribtionId,
                        principalSchema: "DataFlow",
                        principalTable: "Subscribtions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubscribtionEvents",
                schema: "DataFlow");

            migrationBuilder.DropTable(
                name: "Subscribtions",
                schema: "DataFlow");
        }
    }
}
