using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BloodDonorFinder.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Donors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    BloodGroup = table.Column<string>(type: "TEXT", nullable: false),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ContactNumber = table.Column<string>(type: "TEXT", nullable: false),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false),
                    LastDonationDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donors", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Donors",
                columns: new[] { "Id", "BloodGroup", "City", "ContactNumber", "IsAvailable", "LastDonationDate", "Name" },
                values: new object[,]
                {
                    { 1, "O+", "Ahmedabad", "9876543210", true, new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rahul Sharma" },
                    { 2, "A+", "Ahmedabad", "9876543211", true, new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Priya Patel" },
                    { 3, "B+", "Surat", "9876543212", false, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Amit Verma" },
                    { 4, "O-", "Ahmedabad", "9876543213", true, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sneha Joshi" },
                    { 5, "AB+", "Vadodara", "9876543214", true, new DateTime(2025, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Karan Mehta" },
                    { 6, "A-", "Ahmedabad", "9876543215", true, new DateTime(2025, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Neha Desai" },
                    { 7, "B-", "Surat", "9876543216", true, new DateTime(2025, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vikram Singh" },
                    { 8, "O+", "Rajkot", "9876543217", true, new DateTime(2025, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pooja Iyer" },
                    { 9, "AB-", "Ahmedabad", "9876543218", false, new DateTime(2024, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rohan Gupta" },
                    { 10, "O+", "Vadodara", "9876543219", true, new DateTime(2025, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ananya Rao" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Donors");
        }
    }
}
