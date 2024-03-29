using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.DataSource.Domain.Migrations
{
    /// <inheritdoc />
    public partial class DataSourceInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "datasources");

            migrationBuilder.CreateTable(
                name: "Connection",
                schema: "datasources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EditedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Connection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BrokerConnection",
                schema: "datasources",
                columns: table => new
                {
                    ConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    ClientName = table.Column<string>(type: "text", nullable: false),
                    Port = table.Column<short>(type: "smallint", nullable: false),
                    Protocol = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrokerConnection", x => x.ConnectionId);
                    table.ForeignKey(
                        name: "FK_BrokerConnection_Connection_ConnectionId",
                        column: x => x.ConnectionId,
                        principalSchema: "datasources",
                        principalTable: "Connection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BrokerCredentials",
                schema: "datasources",
                columns: table => new
                {
                    ConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Username = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrokerCredentials", x => x.ConnectionId);
                    table.ForeignKey(
                        name: "FK_BrokerCredentials_Connection_ConnectionId",
                        column: x => x.ConnectionId,
                        principalSchema: "datasources",
                        principalTable: "Connection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BrokerConnection",
                schema: "datasources");

            migrationBuilder.DropTable(
                name: "BrokerCredentials",
                schema: "datasources");

            migrationBuilder.DropTable(
                name: "Connection",
                schema: "datasources");
        }
    }
}
