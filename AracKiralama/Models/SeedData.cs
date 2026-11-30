using Microsoft.EntityFrameworkCore;                            // EF Core (veritabanı aracı) buradan gelir

namespace AracKiralama.Models                                   // Bu dosya AracKiralama.Models grubuna (klasörüne) ait
{
    // Migration sırasında veritabanına eklenecek başlangıç (örnek) verileri.
    public static class SeedData                                // Örnek verileri tutan sınıf
    {
        public static void Seed(this ModelBuilder modelBuilder)  // this ModelBuilder = modelBuilder.Seed() diye çağrılabilen ek metot
        {
            var tarih = new DateTime(2026, 11, 1);              // Örnek kayıtların hepsinde kullanılacak tarih: 1 Kasım 2026

            modelBuilder.Entity<Brand>().HasData(               // Brand tablosuna şu başlangıç (örnek) verilerini ekle:
                new Brand { Id = 1, Name = "Renault", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 1 olan örnek marka kaydı
                new Brand { Id = 2, Name = "Fiat", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 2 olan örnek marka kaydı
                new Brand { Id = 3, Name = "Toyota", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 3 olan örnek marka kaydı
                new Brand { Id = 4, Name = "Volkswagen", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 4 olan örnek marka kaydı
                new Brand { Id = 5, Name = "Hyundai", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 5 olan örnek marka kaydı
                new Brand { Id = 6, Name = "BMW", IsActive = true, Created = tarih, Updated = tarih }  // Id'si 6 olan örnek marka kaydı
            );

            modelBuilder.Entity<Category>().HasData(            // Category tablosuna şu başlangıç (örnek) verilerini ekle:
                new Category { Id = 1, Name = "Ekonomik", Description = "Şehir içi için az yakan, uygun fiyatlı araçlar", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 1 olan örnek kategori kaydı
                new Category { Id = 2, Name = "Orta Sınıf", Description = "Aile ve uzun yol için konforlu sedan araçlar", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 2 olan örnek kategori kaydı
                new Category { Id = 3, Name = "SUV", Description = "Geniş bagajlı, yüksek sürüş pozisyonlu araçlar", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 3 olan örnek kategori kaydı
                new Category { Id = 4, Name = "Lüks", Description = "Üst segment, donanımlı premium araçlar", IsActive = true, Created = tarih, Updated = tarih }  // Id'si 4 olan örnek kategori kaydı
            );

            modelBuilder.Entity<Location>().HasData(            // Location tablosuna şu başlangıç (örnek) verilerini ekle:
                new Location { Id = 1, Name = "Antalya Havalimanı", City = "Antalya", Address = "Dış Hatlar Terminali, Muratpaşa", Phone = "0242 000 00 01", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 1 olan örnek şube kaydı
                new Location { Id = 2, Name = "Antalya Merkez Ofis", City = "Antalya", Address = "Konyaaltı Cad. No:10, Muratpaşa", Phone = "0242 000 00 02", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 2 olan örnek şube kaydı
                new Location { Id = 3, Name = "Alanya Şube", City = "Antalya", Address = "Atatürk Bulvarı No:25, Alanya", Phone = "0242 000 00 03", IsActive = true, Created = tarih, Updated = tarih }  // Id'si 3 olan örnek şube kaydı
            );

            modelBuilder.Entity<Car>().HasData(                 // Car tablosuna şu başlangıç (örnek) verilerini ekle:
                new Car { Id = 1, PhotoUrl = "car1.jpg", BrandId = 1, CategoryId = 1, Model = "Clio", Plate = "07 ABC 101", Year = 2023, FuelType = "Benzin", Transmission = "Manuel", Seats = 5, DailyPrice = 1200, Description = "Şehir içi kullanım için ideal, düşük yakıt tüketimi.", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 1 olan örnek araç kaydı
                new Car { Id = 2, PhotoUrl = "car2.jpg", BrandId = 2, CategoryId = 1, Model = "Egea", Plate = "07 ABC 102", Year = 2022, FuelType = "Dizel", Transmission = "Manuel", Seats = 5, DailyPrice = 1100, Description = "Geniş bagajlı, ekonomik dizel sedan.", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 2 olan örnek araç kaydı
                new Car { Id = 3, PhotoUrl = "car3.jpg", BrandId = 3, CategoryId = 2, Model = "Corolla", Plate = "07 ABC 103", Year = 2024, FuelType = "Hibrit", Transmission = "Otomatik", Seats = 5, DailyPrice = 1900, Description = "Hibrit motor ile hem sessiz hem tasarruflu.", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 3 olan örnek araç kaydı
                new Car { Id = 4, PhotoUrl = "car4.jpg", BrandId = 4, CategoryId = 2, Model = "Passat", Plate = "07 ABC 104", Year = 2023, FuelType = "Dizel", Transmission = "Otomatik", Seats = 5, DailyPrice = 2500, Description = "Uzun yolda konforlu, iş seyahatleri için ideal.", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 4 olan örnek araç kaydı
                new Car { Id = 5, PhotoUrl = "car5.jpg", BrandId = 5, CategoryId = 1, Model = "i20", Plate = "07 ABC 105", Year = 2024, FuelType = "Benzin", Transmission = "Otomatik", Seats = 5, DailyPrice = 1400, Description = "Otomatik vitesli, kolay park edilen hatchback.", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 5 olan örnek araç kaydı
                new Car { Id = 6, PhotoUrl = "car6.jpg", BrandId = 1, CategoryId = 2, Model = "Megane E-Tech", Plate = "07 ABC 106", Year = 2025, FuelType = "Elektrik", Transmission = "Otomatik", Seats = 5, DailyPrice = 2200, Description = "Tam elektrikli, 450 km menzil.", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 6 olan örnek araç kaydı
                new Car { Id = 7, PhotoUrl = "car7.jpg", BrandId = 5, CategoryId = 3, Model = "Tucson", Plate = "07 ABC 107", Year = 2024, FuelType = "Hibrit", Transmission = "Otomatik", Seats = 5, DailyPrice = 2800, Description = "Geniş iç hacim, aile tatilleri için SUV.", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 7 olan örnek araç kaydı
                new Car { Id = 8, PhotoUrl = "car8.jpg", BrandId = 6, CategoryId = 4, Model = "520i", Plate = "07 ABC 108", Year = 2025, FuelType = "Benzin", Transmission = "Otomatik", Seats = 5, DailyPrice = 4500, Description = "Premium donanım, deri koltuk, sürüş asistanları.", IsActive = true, Created = tarih, Updated = tarih }  // Id'si 8 olan örnek araç kaydı
            );

            // Parola her iki kullanıcı için: 123456  (MD5 + tuz ile şifrelenmiş hali)
            modelBuilder.Entity<User>().HasData(                // User tablosuna şu başlangıç (örnek) verilerini ekle:
                new User { Id = 1, FullName = "Sistem Yöneticisi", UserName = "admin", Email = "admin@arackiralama.com", Phone = "0555 000 00 00", TcNo = "11111111110", LicenseNo = "100001", Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", Role = "Admin", PhotoUrl = "no-img.png", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 1 olan örnek kullanıcı kaydı
                new User { Id = 2, FullName = "Deneme Üye", UserName = "uye", Email = "uye@arackiralama.com", Phone = "0555 111 11 11", TcNo = "22222222220", LicenseNo = "123456", Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", Role = "Uye", PhotoUrl = "no-img.png", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 2 olan örnek kullanıcı kaydı
                // Örnek müşteriler (parola: 123456)
                new User { Id = 101, FullName = "Ahmet Yılmaz", UserName = "ahmet", Email = "ahmet.yilmaz@mail.com", Phone = "0532 210 45 67", TcNo = "31245678902", LicenseNo = "348912", Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", Role = "Uye", PhotoUrl = "no-img.png", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 101 olan örnek kullanıcı kaydı
                new User { Id = 102, FullName = "Ayşe Demir", UserName = "ayse", Email = "ayse.demir@mail.com", Phone = "0541 387 22 19", TcNo = "42356789014", LicenseNo = "561274", Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", Role = "Uye", PhotoUrl = "no-img.png", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 102 olan örnek kullanıcı kaydı
                new User { Id = 103, FullName = "Mehmet Kaya", UserName = "mehmet", Email = "mehmet.kaya@mail.com", Phone = "0505 664 81 30", TcNo = "53467890126", LicenseNo = "720635", Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", Role = "Uye", PhotoUrl = "no-img.png", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 103 olan örnek kullanıcı kaydı
                new User { Id = 104, FullName = "Zeynep Çelik", UserName = "zeynep", Email = "zeynep.celik@mail.com", Phone = "0553 905 17 42", TcNo = "64578901238", LicenseNo = "415889", Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", Role = "Uye", PhotoUrl = "no-img.png", IsActive = true, Created = tarih, Updated = tarih },  // Id'si 104 olan örnek kullanıcı kaydı
                new User { Id = 105, FullName = "Emre Şahin", UserName = "emre", Email = "emre.sahin@mail.com", Phone = "0536 448 70 05", TcNo = "75689012340", LicenseNo = "893401", Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", Role = "Uye", PhotoUrl = "no-img.png", IsActive = true, Created = tarih, Updated = tarih }  // Id'si 105 olan örnek kullanıcı kaydı
            );

            // Şubelerde çalışan personel (e-posta ile giriş yaparlar, parola: 123456)
            modelBuilder.Entity<Employee>().HasData(            // Employee tablosuna şu başlangıç (örnek) verilerini ekle:
                new Employee { Id = 1, FullName = "Hakan Arslan", Position = "Şube Müdürü", Phone = "0242 000 10 01", Email = "hakan.arslan@arackiralama.com", HireDate = new DateTime(2021, 3, 1), Salary = 65000, Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", LocationId = 1, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 1 olan örnek çalışan kaydı
                new Employee { Id = 2, FullName = "Elif Koç", Position = "Satış Danışmanı", Phone = "0242 000 10 02", Email = "elif.koc@arackiralama.com", HireDate = new DateTime(2023, 6, 15), Salary = 38000, Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", LocationId = 1, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 2 olan örnek çalışan kaydı
                new Employee { Id = 3, FullName = "Murat Öztürk", Position = "Teslim Görevlisi", Phone = "0242 000 10 03", Email = "murat.ozturk@arackiralama.com", HireDate = new DateTime(2024, 2, 1), Salary = 32000, Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", LocationId = 1, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 3 olan örnek çalışan kaydı
                new Employee { Id = 4, FullName = "Selin Aydın", Position = "Şube Müdürü", Phone = "0242 000 20 01", Email = "selin.aydin@arackiralama.com", HireDate = new DateTime(2020, 9, 7), Salary = 65000, Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", LocationId = 2, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 4 olan örnek çalışan kaydı
                new Employee { Id = 5, FullName = "Burak Yıldız", Position = "Teknisyen", Phone = "0242 000 20 02", Email = "burak.yildiz@arackiralama.com", HireDate = new DateTime(2022, 11, 21), Salary = 40000, Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", LocationId = 2, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 5 olan örnek çalışan kaydı
                new Employee { Id = 6, FullName = "Derya Polat", Position = "Satış Danışmanı", Phone = "0242 000 30 01", Email = "derya.polat@arackiralama.com", HireDate = new DateTime(2025, 4, 14), Salary = 36000, Password = "D41BADDB6EFABFBD4DB451B8D4A578E2", LocationId = 3, IsActive = true, Created = tarih, Updated = tarih }  // Id'si 6 olan örnek çalışan kaydı
            );

            // Grafikte görünsün diye birkaç örnek kiralama
            modelBuilder.Entity<Rental>().HasData(              // Rental tablosuna şu başlangıç (örnek) verilerini ekle:
                new Rental { Id = 1, CarId = 1, UserId = 2, PickupLocationId = 1, ReturnLocationId = 1, StartDate = new DateTime(2026, 9, 5), EndDate = new DateTime(2026, 9, 8), TotalPrice = 3600, Status = RentalStatus.Tamamlandi, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 1 olan örnek kiralama kaydı
                new Rental { Id = 2, CarId = 3, UserId = 2, PickupLocationId = 2, ReturnLocationId = 1, StartDate = new DateTime(2026, 10, 10), EndDate = new DateTime(2026, 10, 14), TotalPrice = 7600, Status = RentalStatus.Tamamlandi, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 2 olan örnek kiralama kaydı
                new Rental { Id = 3, CarId = 4, UserId = 2, PickupLocationId = 1, ReturnLocationId = 3, StartDate = new DateTime(2026, 11, 20), EndDate = new DateTime(2026, 11, 22), TotalPrice = 5000, Status = RentalStatus.Tamamlandi, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 3 olan örnek kiralama kaydı
                new Rental { Id = 4, CarId = 2, UserId = 2, PickupLocationId = 2, ReturnLocationId = 2, StartDate = new DateTime(2026, 12, 1), EndDate = new DateTime(2026, 12, 5), TotalPrice = 4400, Status = RentalStatus.Onaylandi, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 4 olan örnek kiralama kaydı
                new Rental { Id = 5, CarId = 5, UserId = 2, PickupLocationId = 3, ReturnLocationId = 3, StartDate = new DateTime(2026, 12, 3), EndDate = new DateTime(2026, 12, 4), TotalPrice = 1400, Status = RentalStatus.Beklemede, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 5 olan örnek kiralama kaydı
                new Rental { Id = 101, CarId = 3, UserId = 101, PickupLocationId = 1, ReturnLocationId = 1, StartDate = new DateTime(2026, 11, 25), EndDate = new DateTime(2026, 11, 28), TotalPrice = 5700, Status = RentalStatus.Tamamlandi, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 101 olan örnek kiralama kaydı
                new Rental { Id = 102, CarId = 7, UserId = 102, PickupLocationId = 1, ReturnLocationId = 3, StartDate = new DateTime(2026, 12, 10), EndDate = new DateTime(2026, 12, 14), TotalPrice = 11200, Status = RentalStatus.Onaylandi, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 102 olan örnek kiralama kaydı
                new Rental { Id = 103, CarId = 8, UserId = 103, PickupLocationId = 2, ReturnLocationId = 2, StartDate = new DateTime(2026, 12, 20), EndDate = new DateTime(2026, 12, 23), TotalPrice = 13500, Status = RentalStatus.Beklemede, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 103 olan örnek kiralama kaydı
                new Rental { Id = 104, CarId = 1, UserId = 104, PickupLocationId = 2, ReturnLocationId = 1, StartDate = new DateTime(2026, 11, 28), EndDate = new DateTime(2026, 12, 2), TotalPrice = 4800, Status = RentalStatus.Onaylandi, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 104 olan örnek kiralama kaydı
                new Rental { Id = 105, CarId = 6, UserId = 105, PickupLocationId = 1, ReturnLocationId = 1, StartDate = new DateTime(2026, 11, 29), EndDate = new DateTime(2026, 12, 1), TotalPrice = 4400, Status = RentalStatus.Onaylandi, IsActive = true, Created = tarih, Updated = tarih },  // Id'si 105 olan örnek kiralama kaydı
                new Rental { Id = 106, CarId = 4, UserId = 101, PickupLocationId = 2, ReturnLocationId = 2, StartDate = new DateTime(2026, 10, 2), EndDate = new DateTime(2026, 10, 5), TotalPrice = 7500, Status = RentalStatus.Iptal, IsActive = true, Created = tarih, Updated = tarih }  // Id'si 106 olan örnek kiralama kaydı
            );
        }
    }
}
