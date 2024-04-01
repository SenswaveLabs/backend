using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senswave.DataSource.Domain.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedBaseEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                schema: "DataSources",
                table: "BrokerConnections",
                newName: "UpdatedAtUtc");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                schema: "DataSources",
                table: "BrokerConnections",
                newName: "CreatedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAtUtc",
                schema: "DataSources",
                table: "BrokerConnections",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "CreatedAtUtc",
                schema: "DataSources",
                table: "BrokerConnections",
                newName: "CreatedAt");
        }
    }
}
