using AracKiralama.Helpers;                                     // Helpers klasöründeki yardımcı sınıfları kullanacağım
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
    // Araç işlemleri. Listeyi ve detayı yönetici ile çalışan görür,
    // ekleme - düzenleme - silme sadece yöneticiye açıktır.
    [Authorize(Roles = "Admin,Calisan")]                        // Buraya sadece Yönetici ve Çalışan girebilir
    public class CarController : Controller                     // Controller'dan kalıtım: View(), RedirectToAction() gibi metotlar buradan gelir
    {
        private readonly CarRepository _carRepository;          // CarRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly BrandRepository _brandRepository;      // BrandRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly CategoryRepository _categoryRepository;  // CategoryRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly RentalRepository _rentalRepository;    // RentalRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IMapper _mapper;                       // IMapper nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly INotyfService _notyf;                  // INotyfService nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IWebHostEnvironment _env;              // IWebHostEnvironment nesnesini saklayan değişken (readonly = sonradan değiştirilemez)

        public CarController(CarRepository carRepository, BrandRepository brandRepository, CategoryRepository categoryRepository,  // Yapıcı metot: ihtiyaç duyulan nesneleri ASP.NET kendisi verir
                             RentalRepository rentalRepository, IMapper mapper, INotyfService notyf, IWebHostEnvironment env)  // (devamı) env = wwwroot klasörünün yerini bilmek için
        {
            _carRepository = carRepository;                     // ASP.NET'in verdiği nesneyi değişkende sakla
            _brandRepository = brandRepository;                 // ASP.NET'in verdiği nesneyi değişkende sakla
            _categoryRepository = categoryRepository;           // ASP.NET'in verdiği nesneyi değişkende sakla
            _rentalRepository = rentalRepository;               // ASP.NET'in verdiği nesneyi değişkende sakla
            _mapper = mapper;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _notyf = notyf;                                     // ASP.NET'in verdiği nesneyi değişkende sakla
            _env = env;                                         // ASP.NET'in verdiği nesneyi değişkende sakla
        }

        public async Task<IActionResult> Index()                // LİSTELE: /Car/Index sayfası
        {
            var cars = await _carRepository.GetAllWithDetailsAsync();  // Bütün araçları marka ve kategori bilgisiyle getir
            var carModels = _mapper.Map<List<CarModel>>(cars);   // BrandName ve CategoryName otomatik dolar

            // Bugün kirada mı? (Onaylanmış ve bugün tarih aralığında olan kiralama var mı)
            var today = DateTime.Today;                         // Bugünün tarihi
            foreach (var item in carModels)                     // Her araç için dön
            {
                item.IsRentedNow = _rentalRepository.Where(r =>  // Bu araç şu an kirada mı?
                    r.CarId == item.Id &&                       // Aynı araç VE
                    r.Status == RentalStatus.Onaylandi &&       // onaylanmış VE
                    r.StartDate <= today && r.EndDate > today).Any();  // bugün tarih aralığının içinde olan bir kiralama var mı?
            }

            return View(carModels);                             // Sayfayı göster ve carModels verisini sayfaya gönder
        }

        // Araç detayı + bu aracın kiralama geçmişi ve kazancı
        public async Task<IActionResult> Details(int id)        // Aracın detay sayfası
        {
            var car = await _carRepository.GetWithDetailsAsync(id);  // Aracı marka ve kategorisiyle birlikte bul
            if (car == null) return NotFound();                 // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            var rentals = await _rentalRepository.GetAllWithDetailsAsync();  // Bütün kiralamaları araç, müşteri ve şube bilgileriyle getir
            var carRentals = rentals.Where(r => r.CarId == id).ToList();  // Sadece bu araca ait kiralamaları al

            var rentalModels = _mapper.Map<List<RentalModel>>(carRentals);  // Kiralamaları RentalModel listesine çevir
            ViewBag.Rentals = rentalModels;                     // Kiralama listesini sayfaya taşı (ViewBag = sayfaya ek veri çantası)
            ViewBag.TotalIncome = carRentals.Where(r => r.Status != RentalStatus.Iptal).Sum(r => r.TotalPrice);  // Bu aracın kazandırdığı toplam gelir (iptaller hariç)
            ViewBag.TotalDays = carRentals.Where(r => r.Status != RentalStatus.Iptal)  // Bu aracın toplam kirada kaldığı gün sayısı:
                                          .Sum(r => RentalRepository.CalculateDays(r.StartDate, r.EndDate));  // her kiralamanın gün sayısını hesaplayıp topla

            return View(_mapper.Map<CarModel>(car));            // Aracı CarModel'e çevirip detay sayfasında göster
        }

        [Authorize(Roles = "Admin")]                            // Buraya sadece Yönetici girebilir
        public async Task<IActionResult> Add()                  // GET: boş ekleme formunu göster
        {
            await LoadDropDowns();                              // Formdaki açılır listeleri (dropdown) doldur
            return View(new CarModel { IsActive = true });      // "Aktif" kutusu işaretli boş form göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        [Authorize(Roles = "Admin")]                            // Buraya sadece Yönetici girebilir
        public async Task<IActionResult> Add(CarModel carForm)  // POST: araç ekleme formu gönderildi
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                await LoadDropDowns();                          // Formdaki açılır listeleri (dropdown) doldur
                return View(carForm);                           // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            if (_carRepository.Where(c => c.Plate == carForm.Plate).Any())  // Bu plakayla kayıtlı araç var mı?
            {
                _notyf.Error(carForm.Plate + " plakalı araç kayıtlıdır!");  // Sağ altta KIRMIZI hata bildirimi göster
                await LoadDropDowns();                          // Formdaki açılır listeleri (dropdown) doldur
                return View(carForm);                           // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var car = new Car();                                // Boş bir Car nesnesi oluştur
            car.BrandId = carForm.BrandId;                      // Formdan gelen BrandId değerini kayda aktar
            car.CategoryId = carForm.CategoryId;                // Formdan gelen CategoryId değerini kayda aktar
            car.Model = carForm.Model;                          // Formdan gelen Model değerini kayda aktar
            car.Plate = carForm.Plate.ToUpper();                // Plakayı büyük harfe çevirip kaydet
            car.Year = carForm.Year;                            // Formdan gelen Year değerini kayda aktar
            car.FuelType = carForm.FuelType;                    // Formdan gelen FuelType değerini kayda aktar
            car.Transmission = carForm.Transmission;            // Formdan gelen Transmission değerini kayda aktar
            car.Seats = carForm.Seats;                          // Formdan gelen Seats değerini kayda aktar
            car.DailyPrice = carForm.DailyPrice;                // Formdan gelen DailyPrice değerini kayda aktar
            car.Description = carForm.Description;              // Formdan gelen Description değerini kayda aktar
            car.IsActive = carForm.IsActive;                    // Formdan gelen IsActive değerini kayda aktar
            car.PhotoUrl = "no-car.png";                        // Varsayılan fotoğraf: "Fotoğraf Yok" resmi
            if (carForm.PhotoFile != null)                      // Formdan fotoğraf yüklendiyse
            {
                car.PhotoUrl = FileHelper.SavePhoto(carForm.PhotoFile, _env.WebRootPath, "carPhotos");  // Fotoğrafı wwwroot/carPhotos klasörüne kaydet, dosya adını al
            }
            car.Created = DateTime.Now;                         // Eklenme tarihi = şu an
            car.Updated = DateTime.Now;                         // Güncellenme tarihi = şu an
            await _carRepository.AddAsync(car);                 // Veritabanına EKLE (INSERT)

            _notyf.Success("Araç Eklendi");                     // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        [Authorize(Roles = "Admin")]                            // Buraya sadece Yönetici girebilir
        public async Task<IActionResult> Update(int id)         // GET: /Update/3 gibi adreste id=3 gelir, dolu formu göster
        {
            var car = await _carRepository.GetByIdAsync(id);    // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (car == null) return NotFound();                 // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            await LoadDropDowns();                              // Formdaki açılır listeleri (dropdown) doldur
            return View(_mapper.Map<CarModel>(car));            // Aracı CarModel'e çevirip detay sayfasında göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        [Authorize(Roles = "Admin")]                            // Buraya sadece Yönetici girebilir
        public async Task<IActionResult> Update(CarModel carForm)  // POST: araç güncelleme formu gönderildi
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                await LoadDropDowns();                          // Formdaki açılır listeleri (dropdown) doldur
                return View(carForm);                           // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            if (_carRepository.Where(c => c.Plate == carForm.Plate && c.Id != carForm.Id).Any())  // Bu plaka BAŞKA bir araçta (Id'si farklı) kullanılıyor mu?
            {
                _notyf.Error(carForm.Plate + " plakalı başka bir araç kayıtlıdır!");  // Sağ altta KIRMIZI hata bildirimi göster
                await LoadDropDowns();                          // Formdaki açılır listeleri (dropdown) doldur
                return View(carForm);                           // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var car = await _carRepository.GetByIdAsync(carForm.Id);  // Id'si carForm.Id olan kaydı veritabanından bul (yoksa null)
            if (car == null) return NotFound();                 // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            car.BrandId = carForm.BrandId;                      // Formdan gelen BrandId değerini kayda aktar
            car.CategoryId = carForm.CategoryId;                // Formdan gelen CategoryId değerini kayda aktar
            car.Model = carForm.Model;                          // Formdan gelen Model değerini kayda aktar
            car.Plate = carForm.Plate.ToUpper();                // Plakayı büyük harfe çevirip kaydet
            car.Year = carForm.Year;                            // Formdan gelen Year değerini kayda aktar
            car.FuelType = carForm.FuelType;                    // Formdan gelen FuelType değerini kayda aktar
            car.Transmission = carForm.Transmission;            // Formdan gelen Transmission değerini kayda aktar
            car.Seats = carForm.Seats;                          // Formdan gelen Seats değerini kayda aktar
            car.DailyPrice = carForm.DailyPrice;                // Formdan gelen DailyPrice değerini kayda aktar
            car.Description = carForm.Description;              // Formdan gelen Description değerini kayda aktar
            car.IsActive = carForm.IsActive;                    // Formdan gelen IsActive değerini kayda aktar
            if (carForm.PhotoFile != null)   // Yeni fotoğraf seçildiyse değiştir
            {
                car.PhotoUrl = FileHelper.SavePhoto(carForm.PhotoFile, _env.WebRootPath, "carPhotos");  // Fotoğrafı wwwroot/carPhotos klasörüne kaydet, dosya adını al
            }
            car.Updated = DateTime.Now;                         // Güncellenme tarihi = şu an
            await _carRepository.UpdateAsync(car);              // Veritabanında GÜNCELLE (UPDATE)

            _notyf.Success("Araç Güncellendi");                 // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        [Authorize(Roles = "Admin")]                            // Buraya sadece Yönetici girebilir
        public async Task<IActionResult> Delete(int id)         // GET: "Silmek istediğinize emin misiniz?" sayfası
        {
            var car = await _carRepository.GetWithDetailsAsync(id);  // Aracı marka ve kategorisiyle birlikte bul
            if (car == null) return NotFound();                 // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            return View(_mapper.Map<CarModel>(car));            // Aracı CarModel'e çevirip detay sayfasında göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        [Authorize(Roles = "Admin")]                            // Buraya sadece Yönetici girebilir
        public async Task<IActionResult> Delete(CarModel carForm)  // POST: araç silme
        {
            // Kiralama geçmişi olan araç silinmez, pasif yapılması önerilir
            if (_rentalRepository.Where(r => r.CarId == carForm.Id).Any())  // Bu araca ait kiralama varsa silinmez
            {
                _notyf.Error("Bu aracın kiralama kayıtları var, silinemez. Pasif yapabilirsiniz.");  // Sağ altta KIRMIZI hata bildirimi göster
                return RedirectToAction("Index");               // Index sayfasına yönlendir
            }

            await _carRepository.DeleteAsync(carForm.Id);       // Veritabanından SİL (DELETE)
            _notyf.Success("Araç Silindi");                     // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        // Formlardaki açılır listeler (marka, kategori, yakıt, vites)
        private async Task LoadDropDowns()                      // Formdaki açılır listeleri (dropdown) dolduran yardımcı metot
        {
            var brands = await _brandRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            ViewBag.Brands = brands.Where(b => b.IsActive).Select(b => new SelectListItem  // Aktif markaları açılır liste elemanına çevir:
            {
                Text = b.Name,                                  // Listede görünen yazı = marka adı
                Value = b.Id.ToString()                         // Seçilince gönderilen değer = marka Id'si
            }).ToList();                                        // Listeye çevir

            var categories = await _categoryRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            ViewBag.Categories = categories.Where(k => k.IsActive).Select(k => new SelectListItem  // Aktif kategorileri açılır liste elemanına çevir:
            {
                Text = k.Name,                                  // Görünen yazı = kategori adı
                Value = k.Id.ToString()                         // Gönderilen değer = kategori Id'si
            }).ToList();                                        // Listeye çevir

            ViewBag.FuelTypes = new SelectList(new[] { "Benzin", "Dizel", "Hibrit", "Elektrik" });  // Yakıt türü seçenekleri
            ViewBag.Transmissions = new SelectList(new[] { "Manuel", "Otomatik" });  // Vites türü seçenekleri
        }
    }
}
