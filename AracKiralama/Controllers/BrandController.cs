using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using AracKiralama.Repositories;                                // Repositories klasöründeki sınıfları kullanacağım
using AracKiralama.ViewModels;                                  // ViewModels klasöründeki sınıfları kullanacağım
using AspNetCoreHero.ToastNotification.Abstractions;            // Bildirim servisi (INotyfService) buradan gelir
using AutoMapper;                                               // AutoMapper paketini kullanacağım
using Microsoft.AspNetCore.Authorization;                       // [Authorize] yetki etiketi buradan gelir
using Microsoft.AspNetCore.Mvc;                                 // Controller, View, IActionResult buradan gelir

namespace AracKiralama.Controllers                              // Bu dosya AracKiralama.Controllers grubuna (klasörüne) ait
{
    // Marka işlemleri (Listele - Ekle - Düzenle - Sil). Sadece Admin.
    [Authorize(Roles = "Admin")]                                // Buraya sadece Yönetici girebilir
    public class BrandController : Controller                   // Controller'dan kalıtım: View(), RedirectToAction() gibi metotlar buradan gelir
    {
        private readonly BrandRepository _brandRepository;      // BrandRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly CarRepository _carRepository;          // CarRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IMapper _mapper;                       // IMapper nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly INotyfService _notyf;                  // INotyfService nesnesini saklayan değişken (readonly = sonradan değiştirilemez)

        public BrandController(BrandRepository brandRepository, CarRepository carRepository, IMapper mapper, INotyfService notyf)  // Yapıcı metot: bu 4 nesneyi ASP.NET kendisi verir (Dependency Injection)
        {
            _brandRepository = brandRepository;                 // ASP.NET'in verdiği nesneyi değişkende sakla
            _carRepository = carRepository;                     // ASP.NET'in verdiği nesneyi değişkende sakla
            _mapper = mapper;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _notyf = notyf;                                     // ASP.NET'in verdiği nesneyi değişkende sakla
        }

        public async Task<IActionResult> Index()                // LİSTELE: /Brand/Index sayfası
        {
            var brands = await _brandRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            var brandModels = _mapper.Map<List<BrandModel>>(brands);  // Marka listesini BrandModel listesine çevir

            foreach (var item in brandModels)                   // Her marka için tek tek dön
            {
                item.CarCount = _carRepository.Where(c => c.BrandId == item.Id).Count();  // Bu markaya ait kaç araç olduğunu say
            }

            return View(brandModels);                           // Sayfayı göster ve brandModels verisini sayfaya gönder
        }

        public IActionResult Add()                              // GET: boş ekleme formunu göster
        {
            return View(new BrandModel { IsActive = true });    // "Aktif" kutusu işaretli gelen boş bir form göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Add(BrandModel model)  // POST: ekleme formu gönderildi, bilgiler model'in içinde
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            if (_brandRepository.Where(s => s.Name == model.Name).Any())  // Aynı isimde marka zaten kayıtlı mı?
            {
                _notyf.Error(model.Name + " adlı marka kayıtlıdır!");  // Sağ altta KIRMIZI hata bildirimi göster
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var brand = new Brand();                            // Boş bir Brand nesnesi oluştur
            brand.Name = model.Name;                            // Formdan gelen Name değerini kayda aktar
            brand.IsActive = model.IsActive;                    // Formdan gelen IsActive değerini kayda aktar
            brand.Created = DateTime.Now;                       // Eklenme tarihi = şu an
            brand.Updated = DateTime.Now;                       // Güncellenme tarihi = şu an
            await _brandRepository.AddAsync(brand);             // Veritabanına EKLE (INSERT)

            _notyf.Success("Marka Eklendi");                    // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        public async Task<IActionResult> Update(int id)         // GET: /Update/3 gibi adreste id=3 gelir, dolu formu göster
        {
            var brand = await _brandRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (brand == null) return NotFound();               // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            var brandModel = _mapper.Map<BrandModel>(brand);    // Entity'yi BrandModel'e çevir (forma doldurmak için)
            return View(brandModel);                            // Sayfayı göster ve brandModel verisini sayfaya gönder
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Update(BrandModel model)  // POST: güncelleme formu gönderildi
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var brand = await _brandRepository.GetByIdAsync(model.Id);  // Id'si model.Id olan kaydı veritabanından bul (yoksa null)
            if (brand == null) return NotFound();               // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            brand.Name = model.Name;                            // Formdan gelen Name değerini kayda aktar
            brand.IsActive = model.IsActive;                    // Formdan gelen IsActive değerini kayda aktar
            brand.Updated = DateTime.Now;                       // Güncellenme tarihi = şu an
            await _brandRepository.UpdateAsync(brand);          // Veritabanında GÜNCELLE (UPDATE)

            _notyf.Success("Marka Güncellendi");                // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        public async Task<IActionResult> Delete(int id)         // GET: "Silmek istediğinize emin misiniz?" sayfası
        {
            var brand = await _brandRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (brand == null) return NotFound();               // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            var brandModel = _mapper.Map<BrandModel>(brand);    // Entity'yi BrandModel'e çevir (forma doldurmak için)
            return View(brandModel);                            // Sayfayı göster ve brandModel verisini sayfaya gönder
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Delete(BrandModel model)  // POST: "Sil" butonuna basıldı
        {
            // Markaya bağlı araç varsa silmeye izin vermiyoruz
            if (_carRepository.Where(c => c.BrandId == model.Id).Any())  // Bu markaya bağlı araç var mı? Varsa silinmez
            {
                _notyf.Error("Bu markaya ait araçlar var. Önce araçları silmelisiniz!");  // Sağ altta KIRMIZI hata bildirimi göster
                return RedirectToAction("Index");               // Index sayfasına yönlendir
            }

            await _brandRepository.DeleteAsync(model.Id);       // Veritabanından SİL (DELETE)
            _notyf.Success("Marka Silindi");                    // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }
    }
}
