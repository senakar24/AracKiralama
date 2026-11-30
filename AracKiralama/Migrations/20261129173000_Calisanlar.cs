using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AracKiralama.Migrations
{
    /// <summary>
    /// Dördüncü migration: Çalışanlar tablosunu ekler, örnek çalışan, müşteri ve kiralamaları girer.
    /// </summary>
    public partial class Calisanlar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) Çalışanlar tablosu (her çalışan bir şubeye bağlı)
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_LocationId",
                table: "Employees",
                column: "LocationId");

            // 2) Örnek çalışanlar, müşteriler ve kiralamalar
            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Created", "Email", "FullName", "HireDate", "IsActive", "LocationId", "Phone", "Position", "Salary", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "hakan.arslan@arackiralama.com", "Hakan Arslan", new DateTime(2021, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "0242 000 10 01", "Şube Müdürü", 65000m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "elif.koc@arackiralama.com", "Elif Koç", new DateTime(2023, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "0242 000 10 02", "Satış Danışmanı", 38000m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "murat.ozturk@arackiralama.com", "Murat Öztürk", new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "0242 000 10 03", "Teslim Görevlisi", 32000m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "selin.aydin@arackiralama.com", "Selin Aydın", new DateTime(2020, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "0242 000 20 01", "Şube Müdürü", 65000m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "burak.yildiz@arackiralama.com", "Burak Yıldız", new DateTime(2022, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "0242 000 20 02", "Teknisyen", 40000m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "derya.polat@arackiralama.com", "Derya Polat", new DateTime(2025, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "0242 000 30 01", "Satış Danışmanı", 36000m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "FullName", "IsActive", "LicenseNo", "Password", "Phone", "PhotoUrl", "Role", "TcNo", "Updated", "UserName" },
                values: new object[,]
                {
                    { 101, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmet.yilmaz@mail.com", "Ahmet Yılmaz", true, "348912", "D41BADDB6EFABFBD4DB451B8D4A578E2", "0532 210 45 67", "no-img.png", "Uye", "31245678902", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmet" },
                    { 102, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ayse.demir@mail.com", "Ayşe Demir", true, "561274", "D41BADDB6EFABFBD4DB451B8D4A578E2", "0541 387 22 19", "no-img.png", "Uye", "42356789014", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ayse" },
                    { 103, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "mehmet.kaya@mail.com", "Mehmet Kaya", true, "720635", "D41BADDB6EFABFBD4DB451B8D4A578E2", "0505 664 81 30", "no-img.png", "Uye", "53467890126", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "mehmet" },
                    { 104, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "zeynep.celik@mail.com", "Zeynep Çelik", true, "415889", "D41BADDB6EFABFBD4DB451B8D4A578E2", "0553 905 17 42", "no-img.png", "Uye", "64578901238", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "zeynep" },
                    { 105, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "emre.sahin@mail.com", "Emre Şahin", true, "893401", "D41BADDB6EFABFBD4DB451B8D4A578E2", "0536 448 70 05", "no-img.png", "Uye", "75689012340", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "emre" }
                });

            migrationBuilder.InsertData(
                table: "Rentals",
                columns: new[] { "Id", "CarId", "Created", "EndDate", "IsActive", "PickupLocationId", "ReturnLocationId", "StartDate", "Status", "TotalPrice", "Updated", "UserId" },
                values: new object[,]
                {
                    { 101, 3, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 1, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tamamlandı", 5700m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 101 },
                    { 102, 7, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 3, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Onaylandı", 11200m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 102 },
                    { 103, 8, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 2, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Beklemede", 13500m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 103 },
                    { 104, 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 1, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Onaylandı", 4800m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 104 },
                    { 105, 6, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 1, new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Onaylandı", 4400m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 105 },
                    { 106, 4, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 2, new DateTime(2026, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "İptal", 7500m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 101 }
                });

            // 3) Ehliyet numaralarını düzelt (sadece rakam)
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "LicenseNo",
                value: "100001");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "LicenseNo",
                value: "123456");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "Rentals", keyColumn: "Id", keyValue: 101);
            migrationBuilder.DeleteData(table: "Rentals", keyColumn: "Id", keyValue: 102);
            migrationBuilder.DeleteData(table: "Rentals", keyColumn: "Id", keyValue: 103);
            migrationBuilder.DeleteData(table: "Rentals", keyColumn: "Id", keyValue: 104);
            migrationBuilder.DeleteData(table: "Rentals", keyColumn: "Id", keyValue: 105);
            migrationBuilder.DeleteData(table: "Rentals", keyColumn: "Id", keyValue: 106);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "Id", keyValue: 101);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "Id", keyValue: 102);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "Id", keyValue: 103);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "Id", keyValue: 104);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "Id", keyValue: 105);
            migrationBuilder.DropTable(name: "Employees");

            migrationBuilder.UpdateData(table: "Users", keyColumn: "Id", keyValue: 1, column: "LicenseNo", value: "B-000001");
            migrationBuilder.UpdateData(table: "Users", keyColumn: "Id", keyValue: 2, column: "LicenseNo", value: "B-123456");
        }
    }
}
