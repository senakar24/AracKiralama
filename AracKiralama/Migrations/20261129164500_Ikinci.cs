using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AracKiralama.Migrations
{
    /// <summary>
    /// İkinci migration: Kategoriler ve Şubeler tablolarını ekler,
    /// araçlara kategori/koltuk, kiralamalara alış/iade şubesi,
    /// üyelere TC Kimlik ve Ehliyet No sütunlarını ekler.
    /// </summary>
    public partial class Ikinci : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) Yeni tablolar: Kategoriler ve Şubeler
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                });

            // 2) Yeni tabloların başlangıç verileri
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Created", "Description", "IsActive", "Name", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Şehir içi için az yakan, uygun fiyatlı araçlar", true, "Ekonomik", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aile ve uzun yol için konforlu sedan araçlar", true, "Orta Sınıf", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Geniş bagajlı, yüksek sürüş pozisyonlu araçlar", true, "SUV", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Üst segment, donanımlı premium araçlar", true, "Lüks", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "Id", "Address", "City", "Created", "IsActive", "Name", "Phone", "Updated" },
                values: new object[,]
                {
                    { 1, "Dış Hatlar Terminali, Muratpaşa", "Antalya", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Antalya Havalimanı", "0242 000 00 01", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Konyaaltı Cad. No:10, Muratpaşa", "Antalya", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Antalya Merkez Ofis", "0242 000 00 02", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Atatürk Bulvarı No:25, Alanya", "Antalya", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Alanya Şube", "0242 000 00 03", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            // 3) Var olan tablolara yeni sütunlar (eski kayıtlar varsayılan değer alır)
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Cars",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "Seats",
                table: "Cars",
                type: "int",
                nullable: false,
                defaultValue: 5);

            migrationBuilder.AddColumn<int>(
                name: "PickupLocationId",
                table: "Rentals",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "ReturnLocationId",
                table: "Rentals",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "TcNo",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LicenseNo",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            // 4) Örnek kayıtları güncelle ve yeni örnekleri ekle
            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CategoryId", "Description", "Seats" },
                values: new object[] { 1, "Şehir içi kullanım için ideal, düşük yakıt tüketimi.", 5 });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoryId", "Description", "Seats" },
                values: new object[] { 1, "Geniş bagajlı, ekonomik dizel sedan.", 5 });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CategoryId", "Description", "Seats" },
                values: new object[] { 2, "Hibrit motor ile hem sessiz hem tasarruflu.", 5 });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CategoryId", "Description", "Seats" },
                values: new object[] { 2, "Uzun yolda konforlu, iş seyahatleri için ideal.", 5 });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CategoryId", "Description", "Seats" },
                values: new object[] { 1, "Otomatik vitesli, kolay park edilen hatchback.", 5 });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CategoryId", "Description", "Seats" },
                values: new object[] { 2, "Tam elektrikli, 450 km menzil.", 5 });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PickupLocationId", "ReturnLocationId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "PickupLocationId", "ReturnLocationId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "PickupLocationId", "ReturnLocationId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "PickupLocationId", "ReturnLocationId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "PickupLocationId", "ReturnLocationId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "LicenseNo", "TcNo" },
                values: new object[] { "B-000001", "11111111110" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "LicenseNo", "TcNo" },
                values: new object[] { "B-123456", "22222222220" });

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "Created", "IsActive", "Name", "Updated" },
                values: new object[,]
                {
                    { 6, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "BMW", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "BrandId", "CategoryId", "Created", "DailyPrice", "Description", "FuelType", "IsActive", "Model", "PhotoUrl", "Plate", "Seats", "Transmission", "Updated", "Year" },
                values: new object[,]
                {
                    { 7, 5, 3, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2800m, "Geniş iç hacim, aile tatilleri için SUV.", "Hibrit", true, "Tucson", "no-car.png", "07 ABC 107", 5, "Otomatik", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2024 },
                    { 8, 6, 4, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4500m, "Premium donanım, deri koltuk, sürüş asistanları.", "Benzin", true, "520i", "no-car.png", "07 ABC 108", 5, "Otomatik", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2025 }
                });

            // 5) İndeksler ve yabancı anahtarlar (ilişkiler)
            migrationBuilder.CreateIndex(
                name: "IX_Cars_CategoryId",
                table: "Cars",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_PickupLocationId",
                table: "Rentals",
                column: "PickupLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_ReturnLocationId",
                table: "Rentals",
                column: "ReturnLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_Categories_CategoryId",
                table: "Cars",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rentals_Locations_PickupLocationId",
                table: "Rentals",
                column: "PickupLocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rentals_Locations_ReturnLocationId",
                table: "Rentals",
                column: "ReturnLocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Cars_Categories_CategoryId", table: "Cars");
            migrationBuilder.DropForeignKey(name: "FK_Rentals_Locations_PickupLocationId", table: "Rentals");
            migrationBuilder.DropForeignKey(name: "FK_Rentals_Locations_ReturnLocationId", table: "Rentals");

            migrationBuilder.DropTable(name: "Categories");
            migrationBuilder.DropTable(name: "Locations");

            migrationBuilder.DropIndex(name: "IX_Cars_CategoryId", table: "Cars");
            migrationBuilder.DropIndex(name: "IX_Rentals_PickupLocationId", table: "Rentals");
            migrationBuilder.DropIndex(name: "IX_Rentals_ReturnLocationId", table: "Rentals");

            migrationBuilder.DeleteData(table: "Cars", keyColumn: "Id", keyValue: 7);
            migrationBuilder.DeleteData(table: "Cars", keyColumn: "Id", keyValue: 8);
            migrationBuilder.DeleteData(table: "Brands", keyColumn: "Id", keyValue: 6);

            migrationBuilder.DropColumn(name: "CategoryId", table: "Cars");
            migrationBuilder.DropColumn(name: "Seats", table: "Cars");
            migrationBuilder.DropColumn(name: "PickupLocationId", table: "Rentals");
            migrationBuilder.DropColumn(name: "ReturnLocationId", table: "Rentals");
            migrationBuilder.DropColumn(name: "TcNo", table: "Users");
            migrationBuilder.DropColumn(name: "LicenseNo", table: "Users");
        }
    }
}
