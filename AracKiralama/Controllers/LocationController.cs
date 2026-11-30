using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using AracKiralama.Repositories;                                // Repositories klasöründeki sınıfları kullanacağım
using AracKiralama.ViewModels;                                  // ViewModels klasöründeki sınıfları kullanacağım
using AspNetCoreHero.ToastNotification.Abstractions;            // Bildirim servisi (INotyfService) buradan gelir
using AutoMapper;                                               // AutoMapper paketini kullanacağım
using Microsoft.AspNetCore.Authorization;                       // [Authorize] yetki etiketi buradan gelir
using Microsoft.AspNetCore.Mvc;                                 // Controller, View, IActionResult buradan gelir

namespace AracKiralama.Controllers                              // Bu dosya AracKiralama.Controllers grubuna (klasörüne) ait
{
    // Şube / teslim noktaları. Sadece Admin.
    [Authorize(Roles = "Admin")]                                // Buraya sadece Yönetici girebilir
    public class LocationController : Controller                // Controller'dan kalıtım: View(), RedirectToAction() gibi metotlar buradan gelir
    {
        private readonly LocationRepository _locationRepository;  // LocationRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly RentalRepository _rentalRepository;    // RentalRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly EmployeeRepository _employeeRepository;  // EmployeeRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IMapper _mapper;                       // IMapper nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly INotyfService _notyf;                  // INotyfService nesnesini saklayan değişken (readonly = sonradan değiştirilemez)

        public LocationController(LocationRepository locationRepository, RentalRepository rentalRepository, EmployeeRepository employeeRepository, IMapper mapper, INotyfService notyf)  // Yapıcı metot: ihtiyaç duyulan nesneleri ASP.NET kendisi verir
        {
            _locationRepository = locationRepository;           // ASP.NET'in verdiği nesneyi değişkende sakla
            _rentalRepository = rentalRepository;               // ASP.NET'in verdiği nesneyi değişkende sakla
            _employeeRepository = employeeRepository;           // ASP.NET'in verdiği nesneyi değişkende sakla
            _mapper = mapper;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _notyf = notyf;                                     // ASP.NET'in verdiği nesneyi değişkende sakla
        }

        public async Task<IActionResult> Index()                // LİSTELE: /Location/Index sayfası
        {
            var locations = await _locationRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            return View(_mapper.Map<List<LocationModel>>(locations));  // Şubeleri LocationModel listesine çevirip göster
        }

        public IActionResult Add()                              // GET: boş ekleme formunu göster
        {
            return View(new LocationModel { IsActive = true });  // "Aktif" kutusu işaretli boş form göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Add(LocationModel model)  // POST: şube ekleme formu gönderildi
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var location = new Location();                      // Boş bir Location nesnesi oluştur
            location.Name = model.Name;                         // Formdan gelen Name değerini kayda aktar
            location.City = model.City;                         // Formdan gelen City değerini kayda aktar
            location.Address = model.Address;                   // Formdan gelen Address değerini kayda aktar
            location.Phone = model.Phone;                       // Formdan gelen Phone değerini kayda aktar
            location.IsActive = model.IsActive;                 // Formdan gelen IsActive değerini kayda aktar
            location.Created = DateTime.Now;                    // Eklenme tarihi = şu an
            location.Updated = DateTime.Now;                    // Güncellenme tarihi = şu an
            await _locationRepository.AddAsync(location);       // Veritabanına EKLE (INSERT)

            _notyf.Success("Şube Eklendi");                     // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        public async Task<IActionResult> Update(int id)         // GET: /Update/3 gibi adreste id=3 gelir, dolu formu göster
        {
            var location = await _locationRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (location == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            return View(_mapper.Map<LocationModel>(location));  // Şubeyi LocationModel'e çevirip göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Update(LocationModel model)  // POST: şube güncelleme formu gönderildi
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var location = await _locationRepository.GetByIdAsync(model.Id);  // Id'si model.Id olan kaydı veritabanından bul (yoksa null)
            if (location == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            location.Name = model.Name;                         // Formdan gelen Name değerini kayda aktar
            location.City = model.City;                         // Formdan gelen City değerini kayda aktar
            location.Address = model.Address;                   // Formdan gelen Address değerini kayda aktar
            location.Phone = model.Phone;                       // Formdan gelen Phone değerini kayda aktar
            location.IsActive = model.IsActive;                 // Formdan gelen IsActive değerini kayda aktar
            location.Updated = DateTime.Now;                    // Güncellenme tarihi = şu an
            await _locationRepository.UpdateAsync(location);    // Veritabanında GÜNCELLE (UPDATE)

            _notyf.Success("Şube Güncellendi");                 // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        public async Task<IActionResult> Delete(int id)         // GET: "Silmek istediğinize emin misiniz?" sayfası
        {
            var location = await _locationRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (location == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            return View(_mapper.Map<LocationModel>(location));  // Şubeyi LocationModel'e çevirip göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Delete(LocationModel model)  // POST: şube silme
        {
            // Kiralamalarda kullanılmış şube silinmez
            if (_rentalRepository.Where(r => r.PickupLocationId == model.Id || r.ReturnLocationId == model.Id).Any())  // Bu şubeden alınan ya da bu şubeye iade edilen kiralama var mı?
            {
                _notyf.Error("Bu şube kiralamalarda kullanılmış, silinemez. Pasif yapabilirsiniz.");  // Sağ altta KIRMIZI hata bildirimi göster
                return RedirectToAction("Index");               // Index sayfasına yönlendir
            }

            // Çalışanı olan şube silinmez
            if (_employeeRepository.Where(e => e.LocationId == model.Id).Any())  // Bu şubede çalışan var mı?
            {
                _notyf.Error("Bu şubede çalışanlar var. Önce çalışanların şubesini değiştirin!");  // Sağ altta KIRMIZI hata bildirimi göster
                return RedirectToAction("Index");               // Index sayfasına yönlendir
            }

            await _locationRepository.DeleteAsync(model.Id);    // Veritabanından SİL (DELETE)
            _notyf.Success("Şube Silindi");                     // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }
    }
}
