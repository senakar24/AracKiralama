using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AracKiralama.Migrations
{
    /// <inheritdoc />
    public partial class Ilk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BrandId = table.Column<int>(type: "int", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Plate = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    FuelType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Transmission = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DailyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PhotoUrfl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cars_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rentals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CarId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rentals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rentals_Cars_CarId",
                        column: x => x.CarId,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rentals_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "Created", "IsActive", "Name", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Renault", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Fiat", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Toyota", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Volkswagen", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Hyundai", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "FullName", "IsActive", "Password", "Phone", "PhotoUrl", "Role", "Updated", "UserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@arackiralama.com", "Sistem Yöneticisi", true, "D41BADDB6EFABFBD4DB451B8D4A578E2", "0555 000 00 00", "no-img.png", "Admin", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin" },
                    { 2, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "uye@arackiralama.com", "Deneme Üye", true, "D41BADDB6EFABFBD4DB451B8D4A578E2", "0555 111 11 11", "no-img.png", "Uye", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "uye" }
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "BrandId", "Created", "DailyPrice", "Description", "FuelType", "IsActive", "Model", "PhotoUrl", "Plate", "Transmission", "Updated", "Year" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1200m, null, "Benzin", true, "Clio", "no-car.png", "07 ABC 101", "Manuel", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2023 },
                    { 2, 2, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1100m, null, "Dizel", true, "Egea", "no-car.png", "07 ABC 102", "Manuel", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2022 },
                    { 3, 3, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1900m, null, "Hibrit", true, "Corolla", "no-car.png", "07 ABC 103", "Otomatik", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2024 },
                    { 4, 4, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2500m, null, "Dizel", true, "Passat", "no-car.png", "07 ABC 104", "Otomatik", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2023 },
                    { 5, 5, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1400m, null, "Benzin", true, "i20", "no-car.png", "07 ABC 105", "Otomatik", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2024 },
                    { 6, 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2200m, null, "Elektrik", true, "Megane E-Tech", "no-car.png", "07 ABC 106", "Otomatik", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2025 }
                });

            migrationBuilder.InsertData(
                table: "Rentals",
                columns: new[] { "Id", "CarId", "Created", "EndDate", "IsActive", "Note", "StartDate", "Status", "TotalPrice", "Updated", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, new DateTime(2026, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tamamlandı", 3600m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 2, 3, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tamamlandı", 7600m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, 4, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tamamlandı", 5000m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 4, 2, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Onaylandı", 4400m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 5, 5, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Beklemede", 1400m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cars_BrandId",
                table: "Cars",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_Plate",
                table: "Cars",
                column: "Plate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_CarId",
                table: "Rentals",
                column: "CarId");

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_UserId",
                table: "Rentals",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rentals");

            migrationBuilder.DropTable(
                name: "Cars");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Brands");
        }
    }
}
