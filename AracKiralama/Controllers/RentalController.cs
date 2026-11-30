using System.Security.Claims;                                   // Claim (cookie'deki kullanıcı bilgileri) buradan gelir
using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using AracKiralama.Repositories;                                // Repositories klasöründeki sınıfları kullanacağım
using AracKiralama.ViewModels;                                  // ViewModels klasöründeki sınıfları kullanacağım
using AspNetCoreHero.ToastNotification.Abstractions;            // Bildirim servisi (INotyfService) buradan gelir
using AutoMapper;                                               // AutoMapper paketini kullanacağım
using Microsoft.AspNetCore.Authorization;                       // [Authorize] yetki etiketi buradan gelir
using Microsoft.AspNetCore.Mvc;                                 // Controller, View, IActionResult buradan gelir
using Microsoft.AspNetCore.Mvc.Rendering;                       // Açılır liste elemanı (SelectListItem) buradan gelir

namespace AracKiralama.Controllers                              // Bu dosya AracKiralama.Controllers grubuna (klasörüne) ait
{
    // Kiralama işlemleri.
    // [Authorize] -> oturum açan herkes girebilir.
    // Personel (Admin + Calisan) tüm kiralamaları yönetir, üye (Uye) sadece kendi adına kiralar.
    [Authorize]                                                 // Buraya sadece giriş yapmış kullanıcılar girebilir
    public class RentalController : Controller                  // Controller'dan kalıtım: View(), RedirectToAction() gibi metotlar buradan gelir
    {
        private readonly RentalRepository _rentalRepository;    // RentalRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly CarRepository _carRepository;          // CarRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly UserRepository _userRepository;        // UserRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly LocationRepository _locationRepository;  // LocationRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IMapper _mapper;                       // IMapper nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly INotyfService _notyf;                  // INotyfService nesnesini saklayan değişken (readonly = sonradan değiştirilemez)

        public RentalController(RentalRepository rentalRepository, CarRepository carRepository, UserRepository userRepository,  // Yapıcı metot: ihtiyaç duyulan nesneleri ASP.NET kendisi verir
                                LocationRepository locationRepository, IMapper mapper, INotyfService notyf)  // (devamı)
        {
            _rentalRepository = rentalRepository;               // ASP.NET'in verdiği nesneyi değişkende sakla
            _carRepository = carRepository;                     // ASP.NET'in verdiği nesneyi değişkende sakla
            _userRepository = userRepository;                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _locationRepository = locationRepository;           // ASP.NET'in verdiği nesneyi değişkende sakla
            _mapper = mapper;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _notyf = notyf;                                     // ASP.NET'in verdiği nesneyi değişkende sakla
        }

        // ---------------- PERSONEL: Tüm kiralamalar ----------------
        [Authorize(Roles = "Admin,Calisan")]                    // Buraya sadece Yönetici ve Çalışan girebilir
        public async Task<IActionResult> Index(string? status)  // Kiralama listesi. status = üstteki filtre butonlarından gelen durum
        {
            var rentals = await _rentalRepository.GetAllWithDetailsAsync();  // Bütün kiralamaları araç, müşteri ve şube bilgileriyle getir

            if (!string.IsNullOrEmpty(status))   // Duruma göre filtre (Beklemede, Onaylandı ...)
            {
                rentals = rentals.Where(r => r.Status == status).ToList();  // Sadece o durumdaki kiralamaları bırak
            }

            ViewBag.Status = status;                            // Seçili filtreyi sayfaya taşı (butonu renkli göstermek için)
            return View(ToModels(rentals));                     // Kiralamaları RentalModel'e çevirip göster
        }

        // ---------------- ÜYE: Kiralamalarım ----------------
        // Üyenin kiralamaları ana sayfada (vitrin) bir bölüm olarak gösteriliyor.
        // Bu adrese gelen olursa ana sayfadaki "Kiralamalarım" bölümüne gönderiyoruz.
        public IActionResult MyRentals()                        // Eski Kiralamalarım adresi
        {
            return RedirectToAction("Index", "Home", null, "kiralamalarim");  // Vitrindeki Kiralamalarım bölümüne (/#kiralamalarim) yönlendir
        }

        // ---------------- Yeni kiralama formu ----------------
        // carId: Vitrinde "Hemen Kirala" butonuna basılınca araç seçili gelir
        public async Task<IActionResult> Add(int? carId)        // GET: yeni kiralama formu. carId = vitrinde "Hemen Kirala"ya basılan araç
        {
            await LoadDropDowns();                              // Formdaki açılır listeleri (dropdown) doldur
            var model = new RentalModel();                      // Boş bir RentalModel nesnesi oluştur
            if (carId != null)                                  // Bir araç seçilerek gelindiyse
            {
                model.CarId = carId.Value;                      // O aracı formda seçili getir
            }
            return View(model);                                 // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Add(RentalModel model)  // POST: kiralama formu gönderildi
        {
            // Üye kendi adına kiralar, personel (yönetici/çalışan) listeden müşteri seçer
            if (!IsStaff())                                     // Personel değilse (yani müşteriyse)
            {
                model.UserId = GetCurrentUserId();              // Kiralayan = giriş yapan müşterinin kendisi (cookie'deki Id)
            }

            var car = await _carRepository.GetByIdAsync(model.CarId);  // Id'si model.CarId olan kaydı veritabanından bul (yoksa null)
            var check = CheckRules(car, model.StartDate, model.EndDate);  // Kuralları SUNUCUDA tekrar kontrol et (JavaScript atlatılabilir)

            if (!ModelState.IsValid || model.UserId == 0 || !check.Status)  // Form hatalıysa VEYA müşteri seçilmediyse VEYA kurallar tutmadıysa
            {
                if (model.UserId == 0) _notyf.Error("Müşteri Seçiniz!");  // Müşteri seçilmediyse bu hata
                else if (!check.Status) _notyf.Error(check.Message);  // Kural bozulduysa kuralın mesajı
                else _notyf.Error("Lütfen alış ve iade yerini seçiniz!");  // Diğer durumlarda bu hata
                await LoadDropDowns();                          // Formdaki açılır listeleri (dropdown) doldur
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var rental = new Rental();                          // Boş bir Rental nesnesi oluştur
            rental.CarId = model.CarId;                         // Formdan gelen CarId değerini kayda aktar
            rental.UserId = model.UserId;                       // Formdan gelen UserId değerini kayda aktar
            rental.PickupLocationId = model.PickupLocationId;   // Formdan gelen PickupLocationId değerini kayda aktar
            rental.ReturnLocationId = model.ReturnLocationId;   // Formdan gelen ReturnLocationId değerini kayda aktar
            rental.StartDate = model.StartDate.Date;            // .Date = saati at, sadece tarihi kaydet
            rental.EndDate = model.EndDate.Date;                // İade tarihini de saatsiz kaydet
            rental.TotalPrice = check.TotalPrice;       // Ücreti sunucuda hesaplıyoruz, formdan gelene güvenmiyoruz
            rental.Note = model.Note;                           // Formdan gelen Note değerini kayda aktar
            rental.Status = IsStaff() ? RentalStatus.Onaylandi : RentalStatus.Beklemede;  // Personel girdiyse direkt Onaylandı, müşteri girdiyse Beklemede
            rental.IsActive = true;                             // Kayıt aktif olarak başlasın
            rental.Created = DateTime.Now;                      // Eklenme tarihi = şu an
            rental.Updated = DateTime.Now;                      // Güncellenme tarihi = şu an
            await _rentalRepository.AddAsync(rental);           // Veritabanına EKLE (INSERT)

            if (IsStaff())                                      // Personelse
            {
                _notyf.Success("Kiralama kaydedildi ve onaylandı.");  // Sağ altta YEŞİL başarı bildirimi göster
                return RedirectToAction("Index");               // Index sayfasına yönlendir
            }

            _notyf.Success("Kiralama talebiniz alındı. Yönetici onayından sonra kesinleşecektir.");  // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index", "Home", null, "kiralamalarim");  // Vitrindeki Kiralamalarım bölümüne (/#kiralamalarim) yönlendir
        }

        // ---------------- AJAX: Müsaitlik ve ücret kontrolü ----------------
        // Formda araç veya tarih değişince JavaScript bu metodu çağırır, JSON cevap döner.
        public async Task<IActionResult> CheckAvailability(int carId, DateTime startDate, DateTime endDate)  // AJAX: JavaScript'in sayfa yenilenmeden çağırdığı müsaitlik kontrolü
        {
            var car = await _carRepository.GetByIdAsync(carId);  // Id'si carId olan kaydı veritabanından bul (yoksa null)
            var result = CheckRules(car, startDate, endDate);   // Kuralları kontrol et
            return Json(result);                                // Sayfa DEĞİL, JSON veri döndür (JavaScript okuyacak)
        }

        // ---------------- PERSONEL: Durum değiştirme (Onayla / Tamamla / İptal) ----------------
        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        [Authorize(Roles = "Admin,Calisan")]                    // Buraya sadece Yönetici ve Çalışan girebilir
        public async Task<IActionResult> ChangeStatus(int id, string status)  // POST: personel kiralamanın durumunu değiştirir (Onayla / Tamamla / İptal)
        {
            var rental = await _rentalRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (rental == null) return NotFound();              // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            // Beklemedeki bir talep onaylanırken araç o arada başkasına verilmiş olabilir
            if (status == RentalStatus.Onaylandi &&             // Onaylanmak isteniyorsa VE
                !_rentalRepository.IsCarAvailable(rental.CarId, rental.StartDate, rental.EndDate, rental.Id))  // araç o tarihlerde başka bir kiralamada ise
            {
                _notyf.Error("Bu tarihlerde araç başka bir kiralamada. Onaylanamaz!");  // Sağ altta KIRMIZI hata bildirimi göster
                return RedirectToAction("Index");               // Index sayfasına yönlendir
            }

            rental.Status = status;                             // Yeni durumu yaz
            rental.Updated = DateTime.Now;                      // Güncellenme tarihi = şu an
            await _rentalRepository.UpdateAsync(rental);        // Veritabanında GÜNCELLE (UPDATE)

            _notyf.Success("Kiralama durumu: " + status);       // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        // ---------------- ÜYE: Bekleyen talebini iptal etme ----------------
        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        [Authorize(Roles = "Uye")]                              // Buraya sadece Müşteri girebilir
        public async Task<IActionResult> Cancel(int id)         // POST: müşteri bekleyen talebini iptal eder
        {
            var rental = await _rentalRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)

            // Başkasının kiralamasını iptal edemez, sadece "Beklemede" olanı iptal edebilir
            if (rental == null || rental.UserId != GetCurrentUserId() || rental.Status != RentalStatus.Beklemede)  // Kiralama yoksa VEYA başkasınınsa VEYA beklemede değilse iptal edilemez
            {
                _notyf.Error("Bu kiralama iptal edilemez!");    // Sağ altta KIRMIZI hata bildirimi göster
                return RedirectToAction("Index", "Home", null, "kiralamalarim");  // Vitrindeki Kiralamalarım bölümüne (/#kiralamalarim) yönlendir
            }

            rental.Status = RentalStatus.Iptal;                 // Durumu İptal yap
            rental.Updated = DateTime.Now;                      // Güncellenme tarihi = şu an
            await _rentalRepository.UpdateAsync(rental);        // Veritabanında GÜNCELLE (UPDATE)

            _notyf.Success("Kiralama talebiniz iptal edildi.");  // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index", "Home", null, "kiralamalarim");  // Vitrindeki Kiralamalarım bölümüne (/#kiralamalarim) yönlendir
        }

        // ---------------- ADMIN: Silme ----------------
        [Authorize(Roles = "Admin")]                            // Buraya sadece Yönetici girebilir
        public async Task<IActionResult> Delete(int id)         // GET: "Silmek istediğinize emin misiniz?" sayfası
        {
            var rentals = await _rentalRepository.GetAllWithDetailsAsync();  // Bütün kiralamaları araç, müşteri ve şube bilgileriyle getir
            var rental = rentals.FirstOrDefault(r => r.Id == id);  // Id'si eşleşen kiralamayı bul
            if (rental == null) return NotFound();              // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            return View(ToModels(new List<Rental> { rental }).First());  // Tek kiralamayı modele çevirip silme onay sayfasında göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        [Authorize(Roles = "Admin")]                            // Buraya sadece Yönetici girebilir
        public async Task<IActionResult> Delete(RentalModel model)  // POST: kiralama silme
        {
            await _rentalRepository.DeleteAsync(model.Id);      // Veritabanından SİL (DELETE)
            _notyf.Success("Kiralama Silindi");                 // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        // ================= Yardımcı metotlar =================

        // Kiralama kuralları: hem AJAX kontrolünde hem kaydederken aynı metot kullanılır
        private ResultModel CheckRules(Car? car, DateTime startDate, DateTime endDate)  // Kiralama kurallarını kontrol eden metot. Sonucu ResultModel kutusunda döndürür
        {
            var result = new ResultModel();                     // Boş bir ResultModel nesnesi oluştur

            if (car == null || !car.IsActive)                   // Araç yoksa VEYA pasifse
            {
                result.Message = "Lütfen kiralanabilir bir araç seçiniz.";  // hata mesajını yaz
                return result;                                  // Sonucu geri döndür
            }
            if (startDate.Date < DateTime.Today)                // Alış tarihi bugünden önceyse
            {
                result.Message = "Alış tarihi bugünden önce olamaz.";  // hata mesajını yaz
                return result;                                  // Sonucu geri döndür
            }
            if (endDate.Date <= startDate.Date)                 // İade tarihi alıştan önce ya da aynı günse
            {
                result.Message = "İade tarihi alış tarihinden sonra olmalıdır.";  // hata mesajını yaz
                return result;                                  // Sonucu geri döndür
            }
            if (!_rentalRepository.IsCarAvailable(car.Id, startDate.Date, endDate.Date))  // Araç bu tarihlerde doluysa (çakışma kontrolü)
            {
                result.Message = "Bu araç seçilen tarihlerde dolu! Başka tarih veya araç seçiniz.";  // hata mesajını yaz
                return result;                                  // Sonucu geri döndür
            }

            result.Days = RentalRepository.CalculateDays(startDate, endDate);  // Kaç gün kiralandığını hesapla
            result.TotalPrice = result.Days * car.DailyPrice;   // Toplam ücret = gün sayısı x günlük ücret
            result.Status = true;                               // Başarılı!
            result.Message = "Araç müsait! " + result.Days + " gün x " + car.DailyPrice.ToString("N0") + " ₺";  // Başarı mesajı. N0 = sayıyı binlik ayraçlı yaz (1.500)
            return result;                                      // Sonucu geri döndür
        }

        // Personel mi? (Yönetici ya da çalışan)
        private bool IsStaff()                                  // Giriş yapan personel mi? (Yönetici ya da Çalışan)
        {
            return User.IsInRole("Admin") || User.IsInRole("Calisan");  // Rolü Admin VEYA Calisan ise true döndür
        }

        private int GetCurrentUserId()                          // Giriş yapan kullanıcının Id'sini veren metot
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);  // Cookie'deki Id bilgisini oku
            return int.Parse(id ?? "0");                        // Yazıyı sayıya çevir. ?? "0" = boşsa "0" kullan
        }

        private List<RentalModel> ToModels(List<Rental> rentals)  // Kiralama listesini ekranda gösterilecek RentalModel listesine çevirir
        {
            var models = _mapper.Map<List<RentalModel>>(rentals);   // UserFullName otomatik dolar
            for (int i = 0; i < rentals.Count; i++)             // Listedeki her kiralama için dön
            {
                models[i].CarName = rentals[i].Car?.Brand?.Name + " " + rentals[i].Car?.Model;  // Araç adı = Marka + boşluk + Model (Renault Clio). ?. = boşsa hata verme
                models[i].Plate = rentals[i].Car?.Plate;        // Plakayı da ekle
            }
            return models;                                      // Hazırlanan listeyi geri döndür
        }

        private async Task LoadDropDowns()                      // Formdaki açılır listeleri (dropdown) dolduran yardımcı metot
        {
            var locations = await _locationRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            ViewBag.Locations = locations.Where(l => l.IsActive).Select(l => new SelectListItem  // Aktif şubeleri açılır liste elemanına çevir:
            {
                Text = l.Name + " (" + l.City + ")",            // Görünen yazı: Şube adı (Şehir)
                Value = l.Id.ToString()                         // Gönderilen değer = şube Id'si
            }).ToList();                                        // Listeye çevir

            var cars = await _carRepository.GetAllWithDetailsAsync();  // Bütün araçları marka ve kategori bilgisiyle getir
            ViewBag.Cars = cars.Where(c => c.IsActive).Select(c => new SelectListItem  // Aktif araçları açılır liste elemanına çevir:
            {
                Text = c.Brand!.Name + " " + c.Model + " (" + c.Plate + ") - " + c.DailyPrice.ToString("N0") + " ₺/gün",  // Görünen yazı: Marka Model (Plaka) - Ücret ₺/gün
                Value = c.Id.ToString()                         // Gönderilen değer = araç Id'si
            }).ToList();                                        // Listeye çevir

            if (IsStaff())                                      // Personelse
            {
                var users = await _userRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
                ViewBag.Users = users.Where(u => u.IsActive).Select(u => new SelectListItem  // Aktif müşterileri açılır liste elemanına çevir:
                {
                    Text = u.FullName + " (" + u.UserName + ")",  // Görünen yazı: Ad Soyad (kullanıcı adı)
                    Value = u.Id.ToString()                     // Gönderilen değer = müşteri Id'si
                }).ToList();                                    // Listeye çevir
            }
        }
    }
}
