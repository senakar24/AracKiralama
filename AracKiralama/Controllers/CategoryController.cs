using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using AracKiralama.Repositories;                                // Repositories klasöründeki sınıfları kullanacağım
using AracKiralama.ViewModels;                                  // ViewModels klasöründeki sınıfları kullanacağım
using AspNetCoreHero.ToastNotification.Abstractions;            // Bildirim servisi (INotyfService) buradan gelir
using AutoMapper;                                               // AutoMapper paketini kullanacağım
using Microsoft.AspNetCore.Authorization;                       // [Authorize] yetki etiketi buradan gelir
using Microsoft.AspNetCore.Mvc;                                 // Controller, View, IActionResult buradan gelir

namespace AracKiralama.Controllers                              // Bu dosya AracKiralama.Controllers grubuna (klasörüne) ait
{
    // Araç kategorileri (Ekonomik, SUV ...). Sadece Admin.
    [Authorize(Roles = "Admin")]                                // Buraya sadece Yönetici girebilir
    public class CategoryController : Controller                // Controller'dan kalıtım: View(), RedirectToAction() gibi metotlar buradan gelir
    {
        private readonly CategoryRepository _categoryRepository;  // CategoryRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly CarRepository _carRepository;          // CarRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IMapper _mapper;                       // IMapper nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly INotyfService _notyf;                  // INotyfService nesnesini saklayan değişken (readonly = sonradan değiştirilemez)

        public CategoryController(CategoryRepository categoryRepository, CarRepository carRepository, IMapper mapper, INotyfService notyf)  // Yapıcı metot: ihtiyaç duyulan nesneleri ASP.NET kendisi verir
        {
            _categoryRepository = categoryRepository;           // ASP.NET'in verdiği nesneyi değişkende sakla
            _carRepository = carRepository;                     // ASP.NET'in verdiği nesneyi değişkende sakla
            _mapper = mapper;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _notyf = notyf;                                     // ASP.NET'in verdiği nesneyi değişkende sakla
        }

        public async Task<IActionResult> Index()                // LİSTELE: /Category/Index sayfası
        {
            var categories = await _categoryRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            var models = _mapper.Map<List<CategoryModel>>(categories);  // Kategori listesini CategoryModel listesine çevir

            foreach (var item in models)                        // Her kategori için dön
            {
                item.CarCount = _carRepository.Where(c => c.CategoryId == item.Id).Count();  // Bu kategoride kaç araç olduğunu say
            }

            return View(models);                                // Sayfayı göster ve models verisini sayfaya gönder
        }

        public IActionResult Add()                              // GET: boş ekleme formunu göster
        {
            return View(new CategoryModel { IsActive = true });  // "Aktif" kutusu işaretli boş form göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Add(CategoryModel model)  // POST: kategori ekleme formu gönderildi
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            if (_categoryRepository.Where(s => s.Name == model.Name).Any())  // Aynı isimde kategori var mı?
            {
                _notyf.Error(model.Name + " adlı kategori kayıtlıdır!");  // Sağ altta KIRMIZI hata bildirimi göster
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var category = new Category();                      // Boş bir Category nesnesi oluştur
            category.Name = model.Name;                         // Formdan gelen Name değerini kayda aktar
            category.Description = model.Description;           // Formdan gelen Description değerini kayda aktar
            category.IsActive = model.IsActive;                 // Formdan gelen IsActive değerini kayda aktar
            category.Created = DateTime.Now;                    // Eklenme tarihi = şu an
            category.Updated = DateTime.Now;                    // Güncellenme tarihi = şu an
            await _categoryRepository.AddAsync(category);       // Veritabanına EKLE (INSERT)

            _notyf.Success("Kategori Eklendi");                 // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        public async Task<IActionResult> Update(int id)         // GET: /Update/3 gibi adreste id=3 gelir, dolu formu göster
        {
            var category = await _categoryRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (category == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            return View(_mapper.Map<CategoryModel>(category));  // Kaydı ViewModel'e çevirip sayfada göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Update(CategoryModel model)  // POST: kategori güncelleme formu gönderildi
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var category = await _categoryRepository.GetByIdAsync(model.Id);  // Id'si model.Id olan kaydı veritabanından bul (yoksa null)
            if (category == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            category.Name = model.Name;                         // Formdan gelen Name değerini kayda aktar
            category.Description = model.Description;           // Formdan gelen Description değerini kayda aktar
            category.IsActive = model.IsActive;                 // Formdan gelen IsActive değerini kayda aktar
            category.Updated = DateTime.Now;                    // Güncellenme tarihi = şu an
            await _categoryRepository.UpdateAsync(category);    // Veritabanında GÜNCELLE (UPDATE)

            _notyf.Success("Kategori Güncellendi");             // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        public async Task<IActionResult> Delete(int id)         // GET: "Silmek istediğinize emin misiniz?" sayfası
        {
            var category = await _categoryRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (category == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            return View(_mapper.Map<CategoryModel>(category));  // Kaydı ViewModel'e çevirip sayfada göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Delete(CategoryModel model)  // POST: kategori silme
        {
            // Kategoriye bağlı araç varsa silmeye izin vermiyoruz
            if (_carRepository.Where(c => c.CategoryId == model.Id).Any())  // Bu kategoride araç varsa silinmez
            {
                _notyf.Error("Bu kategoride araçlar var. Önce araçların kategorisini değiştirin!");  // Sağ altta KIRMIZI hata bildirimi göster
                return RedirectToAction("Index");               // Index sayfasına yönlendir
            }

            await _categoryRepository.DeleteAsync(model.Id);    // Veritabanından SİL (DELETE)
            _notyf.Success("Kategori Silindi");                 // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }
    }
}
