using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Models
{
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var tarih = new DateTime(2026, 11, 1);

            modelBuilder.Entity<Brand>().HasData(
                new Brand { Id = 1, Name = "Renault", IsActive = true, Created = tarih, Updated = tarih },
                new Brand { Id = 2, Name = "Fiat", IsActive = true, Created = tarih, Updated = tarih },
                new Brand { Id = 3, Name = "Toyota", IsActive = true, Created = tarih, Updated = tarih },
                new Brand { Id = 4, Name = "Volkswagen", IsActive = true, Created = tarih, Updated = tarih },
                new Brand { Id = 5, Name = "Hyundai", IsActive = true, Created = tarih, Updated = tarih },
                new Brand { Id = 6, Name = "BMW", IsActive = true, Created = tarih, Updated = tarih }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Ekonomik", Description = "Şehir içi için az yakan, uygun fiyatlı araçlar", IsActive = true, Created = tarih, Updated = tarih },
                new Category { Id = 2, Name = "Orta Sınıf", Description = "Aile ve uzun yol için konforlu sedan araçlar", IsActive = true, Created = tarih, Updated = tarih },
                new Category { Id = 3, Name = "SUV", Description = "Geniş bagajlı, yüksek sürüş pozisyonlu araçlar", IsActive = true, Created = tarih, Updated = tarih },
                new Category { Id = 4, Name = "Lüks", Description = "Üst segment, donanımlı premium araçlar", IsActive = true, Created = tarih, Updated = tarih }
            );

            modelBuilder.Entity<Location>().HasData(
                new Location { Id = 1, Name = "Antalya Havalimanı", City = "Antalya", Address = "Dış Hatlar Terminali, Muratpaşa", Phone = "0242 000 00 01", IsActive = true, Created = tarih, Updated = tarih },
                new Location { Id = 2, Name = "Antalya Merkez Ofis", City = "Antalya", Address = "Konyaaltı Cad. No:10, Muratpaşa", Phone = "0242 000 00 02", IsActive = true, Created = tarih, Updated = tarih },
                new Location { Id = 3, Name = "Alanya Şube", City = "Antalya", Address = "Atatürk Bulvarı No:25, Alanya", Phone = "0242 000 00 03", IsActive = true, Created = tarih, Updated = tarih }
            );

            modelBuilder.Entity<Car>().HasData(
                new Car { Id = 1, PhotoUrl = "car1.jpg", BrandId = 1, CategoryId = 1, Model = "Clio", Plate = "07 ABC 101", Year = 2023, FuelType = "Benzin", Transmission = "Manuel", Seats = 5, Deposit = 5000, KmLimit = 300, MinAge = 21, ExtraKmPrice = 4, CurrentKm = 18450, MinLicenseYears = 1, DailyPrice = 1200, Description = "Şehir içi kullanım için ideal, düşük yakıt tüketimi.", IsActive = true, Created = tarih, Updated = tarih },
                new Car { Id = 2, PhotoUrl = "car2.jpg", BrandId = 2, CategoryId = 1, Model = "Egea", Plate = "07 ABC 102", Year = 2022, FuelType = "Dizel", Transmission = "Manuel", Seats = 5, Deposit = 5000, KmLimit = 300, MinAge = 21, ExtraKmPrice = 4, CurrentKm = 32100, MinLicenseYears = 1, DailyPrice = 1100, Description = "Geniş bagajlı, ekonomik dizel sedan.", IsActive = true, Created = tarih, Updated = tarih },
                new Car { Id = 3, PhotoUrl = "car3.jpg", BrandId = 3, CategoryId = 2, Model = "Corolla", Plate = "07 ABC 103", Year = 2024, FuelType = "Hibrit", Transmission = "Otomatik", Seats = 5, Deposit = 7500, KmLimit = 300, MinAge = 23, ExtraKmPrice = 4, CurrentKm = 9800, MinLicenseYears = 2, DailyPrice = 1900, Description = "Hibrit motor ile hem sessiz hem tasarruflu.", IsActive = true, Created = tarih, Updated = tarih },
                new Car { Id = 4, PhotoUrl = "car4.jpg", BrandId = 4, CategoryId = 2, Model = "Passat", Plate = "07 ABC 104", Year = 2023, FuelType = "Dizel", Transmission = "Otomatik", Seats = 5, Deposit = 7500, KmLimit = 300, MinAge = 23, ExtraKmPrice = 4, CurrentKm = 41200, MinLicenseYears = 2, DailyPrice = 2500, Description = "Uzun yolda konforlu, iş seyahatleri için ideal.", IsActive = true, Created = tarih, Updated = tarih },
                new Car { Id = 5, PhotoUrl = "car5.jpg", BrandId = 5, CategoryId = 1, Model = "i20", Plate = "07 ABC 105", Year = 2024, FuelType = "Benzin", Transmission = "Otomatik", Seats = 5, Deposit = 5000, KmLimit = 300, MinAge = 21, ExtraKmPrice = 4, CurrentKm = 12300, MinLicenseYears = 1, DailyPrice = 1400, Description = "Otomatik vitesli, kolay park edilen hatchback.", IsActive = true, Created = tarih, Updated = tarih },
                new Car { Id = 6, PhotoUrl = "car6.jpg", BrandId = 1, CategoryId = 2, Model = "Megane E-Tech", Plate = "07 ABC 106", Year = 2025, FuelType = "Elektrik", Transmission = "Otomatik", Seats = 5, Deposit = 7500, KmLimit = 300, MinAge = 23, ExtraKmPrice = 4, CurrentKm = 6500, MinLicenseYears = 2, DailyPrice = 2200, Description = "Tam elektrikli, 450 km menzil.", IsActive = true, Created = tarih, Updated = tarih },
                new Car { Id = 7, PhotoUrl = "car7.jpg", BrandId = 5, CategoryId = 3, Model = "Tucson", Plate = "07 ABC 107", Year = 2024, FuelType = "Hibrit", Transmission = "Otomatik", Seats = 5, Deposit = 10000, KmLimit = 400, MinAge = 25, ExtraKmPrice = 6, CurrentKm = 15800, MinLicenseYears = 3, DailyPrice = 2800, Description = "Geniş iç hacim, aile tatilleri için SUV.", IsActive = true, Created = tarih, Updated = tarih },
                new Car { Id = 8, PhotoUrl = "car8.jpg", BrandId = 6, CategoryId = 4, Model = "520i", Plate = "07 ABC 108", Year = 2025, FuelType = "Benzin", Transmission = "Otomatik", Seats = 5, Deposit = 20000, KmLimit = 400, MinAge = 27, ExtraKmPrice = 8, CurrentKm = 7200, MinLicenseYears = 5, DailyPrice = 4500, Description = "Premium donanım, deri koltuk, sürüş asistanları.", IsActive = true, Created = tarih, Updated = tarih }
            );
        }
    }
}
