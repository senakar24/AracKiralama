using AracKiralama.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Models
{
    public static partial class DbSeeder
    {
        public const string DefaultPassword = "123456";

        public static async Task SeedAsync(IServiceProvider services)
        {
            var db = services.GetRequiredService<AppDbContext>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<AppRole>>();

            await AddRole(roleManager, "Admin", "Sistem yöneticisi. Bütün sayfalara erişir.");
            await AddRole(roleManager, "Calisan", "Şube personeli. Kiralama ve araç işlemlerini yapar.");
            await AddRole(roleManager, "Uye", "Müşteri. Araç kiralar ve kendi kiralamalarını görür.");

            if (!userManager.Users.Any())
            {
                await SeedSampleDataAsync(db, userManager);
            }

            if (!db.RentalLogs.Any())
            {
                await FillHistoryAsync(db);
            }

            if (db.Reviews.Count() < 10)
            {
                await SeedPopularAsync(db, userManager);
            }
        }

        private static async Task SeedSampleDataAsync(AppDbContext db, UserManager<AppUser> userManager)
        {
            var admin = await AddUser(userManager, "admin", "admin@drivego.com", "Sistem Yöneticisi", "0555 000 00 00", "11111111110", "100001", "Admin");
            var uye = await AddUser(userManager, "uye", "uye@drivego.com", "Deneme Üye", "0555 111 11 11", "22222222220", "123456", "Uye");
            var ahmet = await AddUser(userManager, "ahmet", "ahmet.yilmaz@mail.com", "Ahmet Yılmaz", "0532 210 45 67", "31245678902", "348912", "Uye");
            var ayse = await AddUser(userManager, "ayse", "ayse.demir@mail.com", "Ayşe Demir", "0541 387 22 19", "42356789014", "561274", "Uye");
            var mehmet = await AddUser(userManager, "mehmet", "mehmet.kaya@mail.com", "Mehmet Kaya", "0505 664 81 30", "53467890126", "720635", "Uye");
            var zeynep = await AddUser(userManager, "zeynep", "zeynep.celik@mail.com", "Zeynep Çelik", "0553 905 17 42", "64578901238", "415889", "Uye");
            var emre = await AddUser(userManager, "emre", "emre.sahin@mail.com", "Emre Şahin", "0536 448 70 05", "75689012340", "893401", "Uye");

            await AddEmployee(db, userManager, "Hakan Arslan", "Şube Müdürü", "0242 000 10 01", "hakan.arslan@drivego.com", new DateTime(2021, 3, 1), 65000, 1);
            await AddEmployee(db, userManager, "Elif Koç", "Satış Danışmanı", "0242 000 10 02", "elif.koc@drivego.com", new DateTime(2023, 6, 15), 38000, 1);
            await AddEmployee(db, userManager, "Murat Öztürk", "Teslim Görevlisi", "0242 000 10 03", "murat.ozturk@drivego.com", new DateTime(2024, 2, 1), 32000, 1);
            await AddEmployee(db, userManager, "Selin Aydın", "Şube Müdürü", "0242 000 20 01", "selin.aydin@drivego.com", new DateTime(2020, 9, 7), 65000, 2);
            await AddEmployee(db, userManager, "Burak Yıldız", "Teknisyen", "0242 000 20 02", "burak.yildiz@drivego.com", new DateTime(2022, 11, 21), 40000, 2);
            await AddEmployee(db, userManager, "Derya Polat", "Satış Danışmanı", "0242 000 30 01", "derya.polat@drivego.com", new DateTime(2025, 4, 14), 36000, 3);

            var t = DateTime.Today;
            int no = 1;
            AddRental(db, no++, 1, uye.Id, 1, 1, t.AddMonths(-3), 3, RentalStatus.Tamamlandi, true, false, false, false);
            AddRental(db, no++, 3, uye.Id, 2, 1, t.AddMonths(-2), 4, RentalStatus.Tamamlandi, false, true, false, false);
            AddRental(db, no++, 4, ahmet.Id, 1, 3, t.AddMonths(-2).AddDays(10), 8, RentalStatus.Tamamlandi, true, false, false, true);
            AddRental(db, no++, 3, ahmet.Id, 1, 1, t.AddMonths(-1), 3, RentalStatus.Tamamlandi, false, false, false, false);
            AddRental(db, no++, 7, ayse.Id, 1, 3, t.AddMonths(-1).AddDays(5), 5, RentalStatus.Tamamlandi, true, true, true, false);
            AddRental(db, no++, 4, ahmet.Id, 2, 2, t.AddMonths(-1).AddDays(12), 3, RentalStatus.Iptal, false, false, false, false);
            AddRental(db, no++, 1, zeynep.Id, 2, 1, t.AddDays(-2), 4, RentalStatus.Onaylandi, true, false, false, false);
            AddRental(db, no++, 6, emre.Id, 1, 1, t, 2, RentalStatus.Onaylandi, false, false, false, true);
            AddRental(db, no++, 2, uye.Id, 2, 2, t.AddDays(3), 4, RentalStatus.Onaylandi, false, false, true, false);
            AddRental(db, no++, 8, mehmet.Id, 2, 2, t.AddDays(5), 3, RentalStatus.Beklemede, true, true, false, false);
            AddRental(db, no++, 5, uye.Id, 3, 3, t.AddDays(7), 1, RentalStatus.Beklemede, false, false, false, false);
            await db.SaveChangesAsync();
        }

        private static async Task FillHistoryAsync(AppDbContext db)
        {
            var rentals = db.Rentals.Include(r => r.User).OrderBy(r => r.StartDate).ToList();
            if (rentals.Count == 0) return;

            var employees = db.Employees.Where(e => e.IsActive).ToList();
            var cars = db.Cars.ToList();
            var today = DateTime.Today;

            string Staff(int locationId, int no)
            {
                var list = employees.Where(e => e.LocationId == locationId).ToList();
                if (list.Count == 0) list = employees;
                return list.Count == 0 ? "Sistem" : list[no % list.Count].FullName;
            }

            void Log(Rental r, DateTime time, string action, string? by, string role, string? desc = null)
            {
                db.RentalLogs.Add(new RentalLog { RentalId = r.Id, Created = time, Action = action, UserName = by, UserRole = role, Description = desc });
            }

            int Driven(Rental r, Car car)
            {
                int days = Math.Max(1, (r.EndDate - r.StartDate).Days);
                if (r.ReservationCode == "DG100003") return car.KmLimit * days + 180;
                return (int)(car.KmLimit * days * 0.6) + (r.Id * 37 % 120);
            }

            var startKm = new Dictionary<int, int>();
            foreach (var car in cars)
            {
                var done = rentals.Where(r => r.CarId == car.Id && r.Status == RentalStatus.Tamamlandi).Sum(r => Driven(r, car));
                startKm[car.Id] = Math.Max(0, car.CurrentKm - done);
            }

            int i = 0;
            foreach (var r in rentals)
            {
                i++;
                var car = cars.First(c => c.Id == r.CarId);
                var customer = r.User?.FullName ?? "Müşteri";

                var created = r.StartDate.AddDays(-5).AddHours(14);
                if (created > DateTime.Now) created = DateTime.Now.AddMinutes(-30);
                r.Created = created;
                Log(r, created, RentalActions.Olusturuldu, customer, "Müşteri",
                    car.Model + ", " + r.StartDate.ToString("dd.MM.yyyy") + " - " + r.EndDate.ToString("dd.MM.yyyy") + ", tutar " + r.TotalPrice.ToString("N0") + " ₺");

                if (r.Status == RentalStatus.Beklemede) continue;

                var approver = Staff(r.PickupLocationId, i);
                r.ApprovedAt = created.AddHours(2);
                r.ApprovedByName = approver;
                Log(r, r.ApprovedAt.Value, RentalActions.Onaylandi, approver, "Çalışan");

                if (r.Status == RentalStatus.Iptal)
                {
                    r.CancelledAt = created.AddDays(1);
                    r.CancelledByName = customer;
                    r.CancelReason = "Seyahat planım değişti";
                    Log(r, r.CancelledAt.Value, RentalActions.IptalEdildi, customer, "Müşteri", "Sebep: " + r.CancelReason);
                    continue;
                }

                if (r.Status == RentalStatus.Onaylandi && r.StartDate.Date < today) r.Status = RentalStatus.Kirada;
                if (r.Status != RentalStatus.Kirada && r.Status != RentalStatus.Tamamlandi) continue;

                var deliverer = Staff(r.PickupLocationId, i + 1);
                r.DeliveredAt = r.StartDate.AddHours(10).AddMinutes(15);
                r.DeliveredByName = deliverer;
                r.DeliveryKm = startKm[car.Id];
                r.DeliveryFuel = 8;
                r.DeliveryChecklist = string.Join(", ", RentalFees.Checklist);
                r.DeliveryNote = i % 3 == 0 ? "Ön tamponda küçük çizik var" : null;
                Log(r, r.DeliveredAt.Value, RentalActions.TeslimEdildi, deliverer, "Çalışan",
                    "Km: " + r.DeliveryKm.Value.ToString("N0") + ", yakıt: 8/8 (Dolu), ekipmanlar tam" + (r.DeliveryNote != null ? ", not: " + r.DeliveryNote : ""));

                if (r.Status == RentalStatus.Kirada)
                {
                    car.CurrentKm = r.DeliveryKm.Value;
                    continue;
                }

                var receiver = Staff(r.ReturnLocationId, i + 2);
                int lateDays = r.ReservationCode == "DG100004" ? 1 : 0;
                int fuel = r.ReservationCode == "DG100005" ? 6 : 8;
                bool cleaning = r.ReservationCode == "DG100005";
                var returnedAt = r.EndDate.AddDays(lateDays).AddHours(17).AddMinutes(30);
                int returnKm = r.DeliveryKm.Value + Driven(r, car);

                var fee = ReturnCalculator.Calculate(r, car, returnedAt, returnKm, fuel, 0, cleaning);
                r.ReturnedAt = returnedAt;
                r.ReturnedByName = receiver;
                r.ReturnKm = returnKm;
                r.ReturnFuel = fuel;
                r.ReturnNote = cleaning ? "Araç içi çok kirli, özel temizlik gerekti" : "Yeni hasar yok";
                r.ExtraKmFee = fee.ExtraKmFee;
                r.FuelFee = fee.FuelFee;
                r.LateFee = fee.LateFee;
                r.CleaningFee = fee.CleaningFee;
                startKm[car.Id] = returnKm;
                car.CurrentKm = Math.Max(car.CurrentKm, returnKm);
                Log(r, returnedAt, RentalActions.IadeAlindi, receiver, "Çalışan",
                    "Km: " + returnKm.ToString("N0") + " (" + fee.DrivenKm.ToString("N0") + " km yol), yakıt: " + RentalFees.FuelText(fuel) +
                    ", ek ücret: " + fee.Total.ToString("N0") + " ₺, depozito iadesi: " + fee.DepositRefund.ToString("N0") + " ₺");
            }
            await db.SaveChangesAsync();

            if (!db.Reviews.Any())
            {
                var samples = new Dictionary<string, (int Puan, string Yorum)>
                {
                    ["DG100001"] = (5, "Araç tertemizdi, teslim çok hızlı oldu. Tekrar kiralarım."),
                    ["DG100003"] = (5, "Uzun yolda çok konforluydu. Personel ilgiliydi."),
                    ["DG100005"] = (4, "Geniş ve rahat bir araç. Teslim sırasında biraz bekledik.")
                };
                foreach (var r in rentals.Where(x => x.Status == RentalStatus.Tamamlandi && samples.ContainsKey(x.ReservationCode)))
                {
                    var (puan, yorum) = samples[r.ReservationCode];
                    var time = (r.ReturnedAt ?? r.EndDate).AddDays(1);
                    db.Reviews.Add(new Review { RentalId = r.Id, CarId = r.CarId, UserId = r.UserId, Rating = puan, Comment = yorum, IsActive = true, Created = time, Updated = time });
                    Log(r, time, RentalActions.Degerlendirildi, r.User?.FullName, "Müşteri", puan + " yıldız");
                }
                await db.SaveChangesAsync();
            }
        }

        private static async Task AddRole(RoleManager<AppRole> roleManager, string name, string description)
        {
            if (!await roleManager.RoleExistsAsync(name))
            {
                await roleManager.CreateAsync(new AppRole { Name = name, Description = description });
            }
        }

        private static async Task<AppUser> AddUser(UserManager<AppUser> userManager, string userName, string email, string fullName,
                                                   string phone, string tcNo, string licenseNo, string role)
        {
            var user = new AppUser
            {
                UserName = userName,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                PhoneNumber = phone,
                TcNo = tcNo,
                LicenseNo = licenseNo,
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            await userManager.CreateAsync(user, DefaultPassword);
            await userManager.AddToRoleAsync(user, role);
            return user;
        }

        private static async Task AddEmployee(AppDbContext db, UserManager<AppUser> userManager, string fullName, string position,
                                              string phone, string email, DateTime hireDate, decimal salary, int locationId)
        {
            var account = await AddUser(userManager, email, email, fullName, phone, "", "", "Calisan");

            db.Employees.Add(new Employee
            {
                FullName = fullName,
                Position = position,
                Phone = phone,
                Email = email,
                HireDate = hireDate,
                Salary = salary,
                LocationId = locationId,
                AppUserId = account.Id,
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            });
        }

        private static void AddRental(AppDbContext db, int no, int carId, int userId, int pickupId, int returnId, DateTime start, int days,
                                      string status, bool insurance, bool extraDriver, bool childSeat, bool navigation)
        {
            var car = db.Cars.Find(carId)!;
            var price = PriceCalculator.Calculate(car.DailyPrice, days, insurance, extraDriver, childSeat, navigation, pickupId != returnId);

            db.Rentals.Add(new Rental
            {
                ReservationCode = "DG" + (100000 + no).ToString(),
                CarId = carId,
                UserId = userId,
                PickupLocationId = pickupId,
                ReturnLocationId = returnId,
                StartDate = start.Date,
                EndDate = start.Date.AddDays(days),
                HasInsurance = insurance,
                HasExtraDriver = extraDriver,
                HasChildSeat = childSeat,
                HasNavigation = navigation,
                ExtrasPrice = price.ExtrasPrice,
                DiscountAmount = price.Discount,
                OneWayFee = price.OneWayFee,
                TotalPrice = price.TotalPrice,
                Status = status,
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            });
        }
    }
}
