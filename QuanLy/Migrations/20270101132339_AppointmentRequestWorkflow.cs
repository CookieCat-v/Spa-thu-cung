using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLy.Migrations
{
    /// <inheritdoc />
    public partial class AppointmentRequestWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ClerkMessage",
                table: "Appointments",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "NeedsReview",
                table: "Appointments",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PetBreedSnapshot",
                table: "Appointments",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PetNameSnapshot",
                table: "Appointments",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PetTypeSnapshot",
                table: "Appointments",
                type: "TEXT",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClerkMessage",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "NeedsReview",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "PetBreedSnapshot",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "PetNameSnapshot",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "PetTypeSnapshot",
                table: "Appointments");
        }
    }
}
