using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AracKiralama.Migrations
{
    /// <summary>
    /// Beşinci migration: Çalışanların sisteme giriş yapabilmesi için Employees tablosuna Password sütunu ekler.
    /// Var olan çalışanların parolası 123456 olur (MD5 + tuz ile şifrelenmiş hali).
    /// </summary>
    public partial class CalisanGirisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "D41BADDB6EFABFBD4DB451B8D4A578E2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Password",
                table: "Employees");
        }
    }
}
