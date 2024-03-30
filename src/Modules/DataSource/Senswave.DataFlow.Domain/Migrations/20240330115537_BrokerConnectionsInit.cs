using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.DataSource.Domain.Migrations
{
    /// <inheritdoc />
    public partial class BrokerConnectionsInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "DataSources");

            migrationBuilder.CreateTable(
                name: "BrokerConnections",
                schema: "DataSources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrokerConnections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BrokerCredentials",
                schema: "DataSources",
                columns: table => new
                {
                    BrokerConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Username = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrokerCredentials", x => x.BrokerConnectionId);
                    table.ForeignKey(
                        name: "FK_BrokerCredentials_BrokerConnections_BrokerConnectionId",
                        column: x => x.BrokerConnectionId,
                        principalSchema: "DataSources",
                        principalTable: "BrokerConnections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BrokerInfo",
                schema: "DataSources",
                columns: table => new
                {
                    BrokerConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    ClientName = table.Column<string>(type: "text", nullable: false),
                    Port = table.Column<short>(type: "smallint", nullable: false),
                    Protocol = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrokerInfo", x => x.BrokerConnectionId);
                    table.ForeignKey(
                        name: "FK_BrokerInfo_BrokerConnections_BrokerConnectionId",
                        column: x => x.BrokerConnectionId,
                        principalSchema: "DataSources",
                        principalTable: "BrokerConnections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BrokerCredentials",
                schema: "DataSources");

            migrationBuilder.DropTable(
                name: "BrokerInfo",
                schema: "DataSources");

            migrationBuilder.DropTable(
                name: "BrokerConnections",
                schema: "DataSources");
        }
    }
}
