using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLy.Migrations
{
    /// <inheritdoc />
    public partial class AppointmentRescheduleRevenue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ProposedAppointmentDate",
                table: "Appointments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RevenueReports",
                columns: table => new
                {
                    RevenueReportId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CalculatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RevenueReports", x => x.RevenueReportId);
                });

            migrationBuilder.CreateTable(
                name: "RevenueReportItems",
                columns: table => new
                {
                    RevenueReportItemId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RevenueReportId = table.Column<int>(type: "INTEGER", nullable: false),
                    AppointmentIdSnapshot = table.Column<int>(type: "INTEGER", nullable: false),
                    AppointmentDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CustomerName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RevenueReportItems", x => x.RevenueReportItemId);
                    table.ForeignKey(
                        name: "FK_RevenueReportItems_RevenueReports_RevenueReportId",
                        column: x => x.RevenueReportId,
                        principalTable: "RevenueReports",
                        principalColumn: "RevenueReportId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RevenueReportItems_RevenueReportId",
                table: "RevenueReportItems",
                column: "RevenueReportId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RevenueReportItems");

            migrationBuilder.DropTable(
                name: "RevenueReports");

            migrationBuilder.DropColumn(
                name: "ProposedAppointmentDate",
                table: "Appointments");
        }
    }
}
