using AracKiralama.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Models
{
    public static partial class DbSeeder
    {
        private static readonly (string Ad, string Kullanici, string Tel)[] Musteriler =
        {
            ("Can Özdemir", "can.ozdemir", "0532 418 22 10"), ("Elif Yıldırım", "elif.yildirim", "0543 219 87 41"),
            ("Burak Aksoy", "burak.aksoy", "0505 731 40 92"), ("Selin Kara", "selin.kara", "0555 602 33 18"),
            ("Mert Doğan", "mert.dogan", "0533 845 19 07"), ("Deniz Arslan", "deniz.arslan", "0542 127 68 55"),
            ("Ece Şimşek", "ece.simsek", "0536 390 14 26"), ("Oğuz Çetin", "oguz.cetin", "0507 664 02 39"),
            ("Gizem Koç", "gizem.koc", "0552 918 47 61"), ("Kerem Aydın", "kerem.aydin", "0531 275 83 04"),
            ("Melis Erdem", "melis.erdem", "0544 503 29 70"), ("Tolga Kurt", "tolga.kurt", "0538 146 92 13"),
            ("Buse Öztürk", "buse.ozturk", "0554 781 05 46"), ("Hakan Yüce", "hakan.yuce", "0506 329 71 88"),
            ("İrem Polat", "irem.polat", "0535 667 40 25"), ("Serkan Uçar", "serkan.ucar", "0541 852 16 97"),
            ("Aslı Tekin", "asli.tekin", "0553 410 78 32"), ("Volkan Güneş", "volkan.gunes", "0532 984 25 60"),
            ("Pınar Avcı", "pinar.avci", "0545 238 91 14"), ("Emir Bozkurt", "emir.bozkurt", "0537 571 36 49")
        };

        private static readonly string[] Yorum5 =
        {
            "Araç tertemiz ve bakımlıydı, teslim 5 dakikada bitti. Kesinlikle tekrar kiralarım.",
            "Havalimanında personel bizi bekliyordu, çok hızlı ve güler yüzlü bir hizmet.",
            "Fiyat / performans olarak çok iyi. Yakıt tüketimi de beklediğimden azdı.",
            "Aile tatilimizde hiçbir sorun yaşamadık, bebek koltuğu da temiz ve sağlamdı.",
            "Online rezervasyon çok kolaydı, onay hemen geldi. Araç neredeyse sıfır gibiydi.",
            "Farklı şubeye bıraktık, hiçbir sorun çıkmadı. Teşekkürler DriveGo!",
            "Sözleşme ve teslim tutanağı çok net, sürpriz ücret yok. Güvenilir firma.",
            "İkinci kez kiralıyorum, yine çok memnun kaldım."
        };
        private static readonly string[] Yorum4 =
        {
            "Araç güzeldi, sadece teslimde biraz bekledik.",
            "Genel olarak memnunum. İç temizlik biraz daha iyi olabilirdi.",
            "Konforlu bir araç, uzun yolda yormadı. Navigasyon biraz eskiydi.",
            "Hızlı onay ve uygun fiyat. Bir dahaki sefere yine buradan kiralarım.",
            "Personel ilgiliydi, araç temizdi. Bagaj beklediğimden biraz küçüktü."
        };
        private static readonly string[] Yorum3 =
        {
            "Araç iyiydi ama teslim saatinde yoğunluk vardı, 20 dakika bekledik.",
            "Fena değil. Yakıt deposu tam dolu değildi, tutanağa yazdırdık."
        };

        private static async Task SeedPopularAsync(AppDbContext db, UserManager<AppUser> userManager)
        {
            var today = DateTime.Today;

            var customerIds = new List<int>();
            for (int k = 0; k < Musteriler.Length; k++)
            {
                var m = Musteriler[k];
                var user = await userManager.FindByNameAsync(m.Kullanici);
                if (user == null)
                {
                    string tc = (10000000000L + 7919L * (k + 11) * 1013L).ToString().Substring(0, 10) + "0";
                    user = await AddUser(userManager, m.Kullanici, m.Kullanici + "@mail.com", m.Ad, m.Tel, tc, (400000 + k * 3571).ToString(), "Uye");
                    user.Created = today.AddDays(-200 + k * 7);
                    await userManager.UpdateAsync(user);
                }
                customerIds.Add(user.Id);
            }

            var cars = db.Cars.Where(c => c.IsActive).OrderBy(c => c.Id).ToList();
            var employees = db.Employees.Where(e => e.IsActive).ToList();
            var users = db.Users.ToDictionary(u => u.Id, u => u.FullName);
            var existing = db.Rentals.Where(r => r.Status != RentalStatus.Iptal)
                                     .Select(r => new { r.CarId, r.StartDate, r.EndDate }).ToList();
            var added = new List<Rental>();

            bool Free(int carId, DateTime s, DateTime e) =>
                !existing.Any(x => x.CarId == carId && x.StartDate < e && x.EndDate > s) &&
                !added.Any(x => x.CarId == carId && x.Status != RentalStatus.Iptal && x.StartDate < e && x.EndDate > s);

            string Staff(int locationId, int no)
            {
                var list = employees.Where(e => e.LocationId == locationId).ToList();
                if (list.Count == 0) list = employees;
                return list.Count == 0 ? "Sistem" : list[no % list.Count].FullName;
            }

            int seq = 0;
            Rental? Add(Car car, DateTime start, int days, string status, int pickup, int ret)
            {
                var end = start.AddDays(days);
                if (!Free(car.Id, start, end)) return null;
                seq++;
                bool ins = seq % 3 == 0, drv = seq % 5 == 0, child = seq % 7 == 0, nav = seq % 4 == 0;
                var price = PriceCalculator.Calculate(car.DailyPrice, days, ins, drv, child, nav, pickup != ret);
                string code;
                do { code = "DG" + new string(Enumerable.Range(0, 6).Select(_ => "ABCDEFGHJKLMNPRSTUVYZ23456789"[Random.Shared.Next(29)]).ToArray()); }
                while (db.Rentals.Any(r => r.ReservationCode == code) || added.Any(r => r.ReservationCode == code));

                var r = new Rental
                {
                    ReservationCode = code, CarId = car.Id, UserId = customerIds[(seq * 7) % customerIds.Count],
                    PickupLocationId = pickup, ReturnLocationId = ret, StartDate = start, EndDate = end,
                    HasInsurance = ins, HasExtraDriver = drv, HasChildSeat = child, HasNavigation = nav,
                    ExtrasPrice = price.ExtrasPrice, DiscountAmount = price.Discount, OneWayFee = price.OneWayFee, TotalPrice = price.TotalPrice,
                    Status = status, IsActive = true, Created = start.AddDays(-(3 + seq % 10)).AddHours(9 + seq % 11), Updated = DateTime.Now
                };
                if (r.Created > DateTime.Now) r.Created = DateTime.Now.AddHours(-(1 + seq % 20));
                added.Add(r);
                return r;
            }

            int[] sure = { 3, 2, 5, 4, 7, 3, 2, 6, 4, 3, 8, 2 };
            int[] ara = { 2, 4, 1, 3, 6, 2, 5, 3, 1, 4 };
            foreach (var car in cars)
            {
                var cursor = today.AddDays(-175 + car.Id * 2);
                int n = car.Id;
                while (true)
                {
                    int days = sure[n % sure.Length];
                    if (cursor.AddDays(days) >= today.AddDays(-1)) break;
                    int pickup = 1 + (n % 3);
                    int ret = n % 6 == 0 ? 1 + ((n + 1) % 3) : pickup;
                    var status = n % 17 == 0 ? RentalStatus.Iptal : RentalStatus.Tamamlandi;
                    Add(car, cursor, days, status, pickup, ret);
                    cursor = cursor.AddDays(days + ara[n % ara.Length]);
                    n++;
                }
            }

            void Try(int carId, int startOffset, int days, string status, int pickup, int ret)
            {
                var car = cars.FirstOrDefault(c => c.Id == carId);
                if (car != null) Add(car, today.AddDays(startOffset), days, status, pickup, ret);
            }
            Try(3, -2, 4, RentalStatus.Kirada, 1, 1);
            Try(4, -3, 5, RentalStatus.Kirada, 2, 2);
            Try(7, -1, 3, RentalStatus.Kirada, 1, 3);
            Try(6, -4, 4, RentalStatus.Kirada, 2, 2);
            Try(5, -5, 3, RentalStatus.Kirada, 3, 3);
            Try(8, 0, 3, RentalStatus.Onaylandi, 1, 1);
            Try(2, 1, 1, RentalStatus.Onaylandi, 2, 2);
            Try(1, 6, 4, RentalStatus.Onaylandi, 1, 1);
            Try(4, 8, 6, RentalStatus.Onaylandi, 2, 1);
            Try(6, 10, 3, RentalStatus.Beklemede, 2, 2);
            Try(7, 12, 5, RentalStatus.Beklemede, 1, 1);
            Try(3, 15, 2, RentalStatus.Beklemede, 3, 3);
            Try(2, 20, 7, RentalStatus.Onaylandi, 1, 3);

            db.Rentals.AddRange(added);
            await db.SaveChangesAsync();

            int no = 0;
            foreach (var r in added.OrderBy(x => x.StartDate))
            {
                no++;
                var car = cars.First(c => c.Id == r.CarId);
                var customer = users.TryGetValue(r.UserId, out var ad) ? ad : "Müşteri";

                int KmAt(DateTime d) => Math.Max(1000, car.CurrentKm - (int)(today - d.Date).TotalDays * 55);

                LogAdd(db, r, r.Created, RentalActions.Olusturuldu, customer, "Müşteri",
                    car.Model + ", " + r.StartDate.ToString("dd.MM.yyyy") + " - " + r.EndDate.ToString("dd.MM.yyyy") + ", tutar " + r.TotalPrice.ToString("N0") + " ₺");
                if (r.Status == RentalStatus.Beklemede) continue;

                r.ApprovedAt = r.Created.AddMinutes(25 + no * 7 % 90);
                if (r.ApprovedAt > DateTime.Now) r.ApprovedAt = DateTime.Now.AddMinutes(-10);
                r.ApprovedByName = Staff(r.PickupLocationId, no);
                LogAdd(db, r, r.ApprovedAt.Value, RentalActions.Onaylandi, r.ApprovedByName, "Çalışan");

                if (r.Status == RentalStatus.Iptal)
                {
                    r.CancelledAt = r.ApprovedAt.Value.AddDays(1);
                    r.CancelledByName = customer;
                    r.CancelReason = no % 2 == 0 ? "Seyahat planım değişti" : "Uçuşum iptal oldu";
                    LogAdd(db, r, r.CancelledAt.Value, RentalActions.IptalEdildi, customer, "Müşteri", "Sebep: " + r.CancelReason);
                    continue;
                }
                if (r.Status == RentalStatus.Onaylandi) continue;

                r.DeliveredAt = r.StartDate.AddHours(9 + no % 6).AddMinutes(no * 13 % 60);
                if (r.DeliveredAt > DateTime.Now) r.DeliveredAt = DateTime.Now.AddHours(-1);
                r.DeliveredByName = Staff(r.PickupLocationId, no + 1);
                r.DeliveryKm = KmAt(r.StartDate);
                r.DeliveryFuel = 8;
                r.DeliveryChecklist = string.Join(", ", RentalFees.Checklist);
                r.DeliveryNote = no % 5 == 0 ? "Arka tamponda küçük çizik var" : null;
                LogAdd(db, r, r.DeliveredAt.Value, RentalActions.TeslimEdildi, r.DeliveredByName, "Çalışan",
                    "Km: " + r.DeliveryKm.Value.ToString("N0") + ", yakıt: 8/8 (Dolu), ekipmanlar tam" + (r.DeliveryNote != null ? ", not: " + r.DeliveryNote : ""));
                if (r.Status == RentalStatus.Kirada) continue;

                int days = Math.Max(1, (r.EndDate - r.StartDate).Days);
                int driven = no % 9 == 0 ? car.KmLimit * days + 60 + no % 150 : (int)(car.KmLimit * days * (0.35 + (no % 5) * 0.1));
                int fuel = no % 7 == 0 ? 6 : 8;
                int late = no % 13 == 0 ? 1 : 0;
                var returnedAt = r.EndDate.AddDays(late).AddHours(15 + no % 4).AddMinutes(no * 7 % 60);
                var fee = ReturnCalculator.Calculate(r, car, returnedAt, r.DeliveryKm.Value + driven, fuel, 0, false);
                r.ReturnedAt = returnedAt;
                r.ReturnedByName = Staff(r.ReturnLocationId, no + 2);
                r.ReturnKm = r.DeliveryKm.Value + driven;
                r.ReturnFuel = fuel;
                r.ReturnNote = "Yeni hasar yok";
                r.ExtraKmFee = fee.ExtraKmFee;
                r.FuelFee = fee.FuelFee;
                r.LateFee = fee.LateFee;
                LogAdd(db, r, returnedAt, RentalActions.IadeAlindi, r.ReturnedByName, "Çalışan",
                    "Km: " + r.ReturnKm.Value.ToString("N0") + " (" + driven.ToString("N0") + " km yol), yakıt: " + RentalFees.FuelText(fuel) +
                    ", ek ücret: " + fee.Total.ToString("N0") + " ₺, depozito iadesi: " + fee.DepositRefund.ToString("N0") + " ₺");

                if (no % 4 != 3)
                {
                    int puan = no % 11 == 0 ? 3 : (no % 3 == 0 ? 4 : 5);
                    string yorum = puan == 5 ? Yorum5[no % Yorum5.Length] : puan == 4 ? Yorum4[no % Yorum4.Length] : Yorum3[no % Yorum3.Length];
                    var time = returnedAt.AddHours(5 + no % 30);
                    db.Reviews.Add(new Review { RentalId = r.Id, CarId = r.CarId, UserId = r.UserId, Rating = puan, Comment = yorum, IsActive = true, Created = time, Updated = time });
                    LogAdd(db, r, time, RentalActions.Degerlendirildi, customer, "Müşteri", puan + " yıldız");
                }
            }

            foreach (var r in added.Where(x => x.Status == RentalStatus.Kirada))
            {
                var car = cars.First(c => c.Id == r.CarId);
                car.CurrentKm = Math.Max(car.CurrentKm, r.DeliveryKm ?? 0);
            }
            await db.SaveChangesAsync();
        }

        private static void LogAdd(AppDbContext db, Rental r, DateTime time, string action, string? by, string role, string? desc = null)
        {
            db.RentalLogs.Add(new RentalLog { RentalId = r.Id, Created = time, Action = action, UserName = by, UserRole = role, Description = desc });
        }
    }
}
