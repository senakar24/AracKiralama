using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using AracKiralama.Repositories;                                // Repositories klasöründeki sınıfları kullanacağım
using AracKiralama.ViewModels;                                  // ViewModels klasöründeki sınıfları kullanacağım
using AutoMapper;                                               // AutoMapper paketini kullanacağım
using Microsoft.AspNetCore.Authorization;                       // [Authorize] yetki etiketi buradan gelir
using Microsoft.AspNetCore.Mvc;                                 // Controller, View, IActionResult buradan gelir

namespace AracKiralama.Controllers                              // Bu dosya AracKiralama.Controllers grubuna (klasörüne) ait
{
    // Yönetim paneli ana sayfası. Yönetici ve çalışan girebilir.
    [Authorize(Roles = "Admin,Calisan")]                        // Buraya sadece Yönetici ve Çalışan girebilir
    public class AdminController : Controller                   // Controller'dan kalıtım: View(), RedirectToAction() gibi metotlar buradan gelir
    {
        private readonly CarRepository _carRepository;          // CarRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly RentalRepository _rentalRepository;    // RentalRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IMapper _mapper;                       // IMapper nesnesini saklayan değişken (readonly = sonradan değiştirilemez)

        public AdminController(CarRepository carRepository, RentalRepository rentalRepository, IMapper mapper)  // Yapıcı metot: ihtiyaç duyulan nesneleri ASP.NET kendisi verir
        {
            _carRepository = carRepository;                     // ASP.NET'in verdiği nesneyi değişkende sakla
            _rentalRepository = rentalRepository;               // ASP.NET'in verdiği nesneyi değişkende sakla
            _mapper = mapper;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
        }

        public async Task<IActionResult> Index()                // /Admin/Index sayfası (Gösterge Paneli)
        {
            var today = DateTime.Today;                         // Bugünün tarihi
            var cars = await _carRepository.GetAllAsync();      // Tablodaki bütün kayıtları getir
            var rentals = await _rentalRepository.GetAllWithDetailsAsync();  // Bütün kiralamaları araç, müşteri ve şube bilgileriyle getir

            // Şu an kirada olan araçlar: onaylanmış ve bugün tarih aralığının içinde
            var rentedCarIds = rentals                          // Şu an kirada olan araçların Id listesi:
                .Where(r => r.Status == RentalStatus.Onaylandi && r.StartDate <= today && r.EndDate > today)  // Onaylanmış ve bugün tarih aralığının içinde olan kiralamalar
                .Select(r => r.CarId)                           // Sadece araç Id'lerini al
                .Distinct()                                     // Aynı Id iki kez varsa tek say
                .ToList();                                      // Listeye çevir

            var model = new DashboardModel();                   // Boş bir DashboardModel nesnesi oluştur
            model.TotalCars = cars.Count(c => c.IsActive);      // Toplam aktif araç sayısı
            model.AvailableCars = cars.Count(c => c.IsActive && !rentedCarIds.Contains(c.Id));  // Müsait araç = aktif olup kirada OLMAYAN araçlar
            model.PendingRentals = rentals.Count(r => r.Status == RentalStatus.Beklemede);  // Onay bekleyen kiralama sayısı
            model.MonthlyIncome = rentals                       // Bu ayın geliri:
                .Where(r => r.Status != RentalStatus.Iptal && r.StartDate.Year == today.Year && r.StartDate.Month == today.Month)  // İptal olmayan ve başlangıcı bu ay/bu yıl olan kiralamalar
                .Sum(r => r.TotalPrice);                        // Ücretlerini topla

            var todayPickups = rentals.Where(r => r.StartDate.Date == today && r.Status == RentalStatus.Onaylandi).ToList();  // Bugün teslim alınacak araçlar
            var todayReturns = rentals.Where(r => r.EndDate.Date == today && r.Status == RentalStatus.Onaylandi).ToList();  // Bugün iade edilecek araçlar
            model.TodayPickups = ToModels(todayPickups);        // Bugün alınacakları ViewModel listesine çevir
            model.TodayReturns = ToModels(todayReturns);        // Bugün iade edilecekleri ViewModel listesine çevir

            return View(model);                                 // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
        }

        // AJAX: Grafik için son 6 ayın cirosunu JSON olarak döndürür
        public async Task<IActionResult> ChartData()            // AJAX: Grafik için son 6 ayın gelirini JSON olarak verir
        {
            var rentals = await _rentalRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            var months = new List<string>();                    // Ay isimleri listesi (grafiğin alt yazıları)
            var totals = new List<decimal>();                   // Her ayın toplam geliri listesi

            for (int i = 5; i >= 0; i--)                        // 5 ay öncesinden bu aya kadar 6 kez dön
            {
                var month = DateTime.Today.AddMonths(-i);       // i ay önceki tarih
                months.Add(month.ToString("MMMM yyyy"));        // Ay adını ekle (Kasım 2026 gibi)
                totals.Add(rentals                              // O ayın gelirini hesaplayıp listeye ekle:
                    .Where(r => r.Status != RentalStatus.Iptal && r.StartDate.Year == month.Year && r.StartDate.Month == month.Month)  // İptal olmayan ve o ay başlayan kiralamalar
                    .Sum(r => r.TotalPrice));                   // Ücretlerini topla
            }

            return Json(new { months = months, totals = totals });  // Sayfa değil JSON veri döndür: {months:[...], totals:[...]}
        }

        private List<RentalModel> ToModels(List<Rental> rentals)  // Kiralama listesini ekranda gösterilecek RentalModel listesine çevirir
        {
            var models = _mapper.Map<List<RentalModel>>(rentals);  // AutoMapper ile çevir (müşteri adı, şube adları otomatik dolar)
            for (int i = 0; i < rentals.Count; i++)             // Listedeki her kiralama için dön
            {
                models[i].CarName = rentals[i].Car?.Brand?.Name + " " + rentals[i].Car?.Model;  // Araç adı = Marka + boşluk + Model (Renault Clio). ?. = boşsa hata verme
                models[i].Plate = rentals[i].Car?.Plate;        // Plakayı da ekle
            }
            return models;                                      // Hazırlanan listeyi geri döndür
        }
    }
}
