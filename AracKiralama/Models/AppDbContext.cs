using Microsoft.EntityFrameworkCore;                            // EF Core (veritabanı aracı) buradan gelir

namespace AracKiralama.Models                                   // Bu dosya AracKiralama.Models grubuna (klasörüne) ait
{
    // Code-First: Bu sınıftaki DbSet'ler veritabanında tabloya dönüşür.
    public class AppDbContext : DbContext                       // DbContext'ten kalıtım: C# ile veritabanı arasındaki köprü
    {
        public DbSet<Brand> Brands { get; set; }                // Brands tablosu. Kodda _context.Brands ile ulaşılır
        public DbSet<Category> Categories { get; set; }         // Categories tablosu. Kodda _context.Categories ile ulaşılır
        public DbSet<Car> Cars { get; set; }                    // Bu kayda bağlı araçların listesi (bire-çok ilişki)
        public DbSet<Location> Locations { get; set; }          // Locations tablosu. Kodda _context.Locations ile ulaşılır
        public DbSet<Employee> Employees { get; set; }          // Employees tablosu. Kodda _context.Employees ile ulaşılır
        public DbSet<Rental> Rentals { get; set; }              // Bu kayda bağlı kiralamaların listesi (bire-çok ilişki)
        public DbSet<User> Users { get; set; }                  // Users tablosu. Kodda _context.Users ile ulaşılır

        public AppDbContext(DbContextOptions options) : base(options)  // Yapıcı metot: Program.cs'teki ayarları (SQL Server, bağlantı) al
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)  // Tablolar oluşturulurken ek kurallar burada verilir
        {
            // İlişkiler: Kayıtlı veriler yanlışlıkla silinmesin diye "Restrict" kullandık.
            // (Kiralaması olan araç, aracı olan marka/kategori silinemez.)
            modelBuilder.Entity<Car>()                          // Car tablosu için kurallar:
                .HasOne(c => c.Brand).WithMany(b => b.Cars)     // Her aracın bir markası var, bir markanın çok aracı var (bire-çok)
                .HasForeignKey(c => c.BrandId).OnDelete(DeleteBehavior.Restrict);  // Bağlantı BrandId üzerinden. Restrict = aracı olan marka SİLİNEMEZ

            modelBuilder.Entity<Car>()                          // Car tablosu için kurallar:
                .HasOne(c => c.Category).WithMany(k => k.Cars)  // Her aracın bir kategorisi var, bir kategorinin çok aracı var
                .HasForeignKey(c => c.CategoryId).OnDelete(DeleteBehavior.Restrict);  // Bağlantı CategoryId üzerinden. Aracı olan kategori silinemez

            modelBuilder.Entity<Rental>()                       // Rental tablosu için kurallar:
                .HasOne(r => r.Car).WithMany(c => c.Rentals)    // Her kiralamanın bir aracı var, bir aracın çok kiralaması var
                .HasForeignKey(r => r.CarId).OnDelete(DeleteBehavior.Restrict);  // Bağlantı CarId üzerinden. Kiralaması olan araç silinemez

            modelBuilder.Entity<Rental>()                       // Rental tablosu için kurallar:
                .HasOne(r => r.User).WithMany(u => u.Rentals)   // Her kiralamanın bir müşterisi var, bir müşterinin çok kiralaması var
                .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);  // Bağlantı UserId üzerinden. Kiralaması olan müşteri silinemez

            // Rental tablosu Location tablosuna iki kez bağlanıyor (alış ve iade yeri)
            modelBuilder.Entity<Rental>()                       // Rental tablosu için kurallar:
                .HasOne(r => r.PickupLocation).WithMany()       // Her kiralamanın bir alış şubesi var
                .HasForeignKey(r => r.PickupLocationId).OnDelete(DeleteBehavior.Restrict);  // Bağlantı PickupLocationId üzerinden

            modelBuilder.Entity<Rental>()                       // Rental tablosu için kurallar:
                .HasOne(r => r.ReturnLocation).WithMany()       // Her kiralamanın bir iade şubesi var (Location tablosuna 2. bağlantı)
                .HasForeignKey(r => r.ReturnLocationId).OnDelete(DeleteBehavior.Restrict);  // Bağlantı ReturnLocationId üzerinden

            // Her çalışan bir şubeye bağlı. Çalışanı olan şube silinemez.
            modelBuilder.Entity<Employee>()                     // Employee tablosu için kurallar:
                .HasOne(e => e.Location).WithMany()             // Her çalışanın bir şubesi var
                .HasForeignKey(e => e.LocationId).OnDelete(DeleteBehavior.Restrict);  // Bağlantı LocationId üzerinden. Çalışanı olan şube silinemez

            // Plaka ve kullanıcı adı tekrar edemez
            modelBuilder.Entity<Car>().HasIndex(c => c.Plate).IsUnique();  // Plaka benzersiz olmalı: aynı plakadan iki araç olamaz
            modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();  // Kullanıcı adı benzersiz olmalı

            // Başlangıç verileri
            modelBuilder.Seed();                                // SeedData.cs'teki örnek verileri ekle
        }
    }
}
