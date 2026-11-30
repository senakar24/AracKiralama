using AracKiralama.Repositories;                                // Repositories klasöründeki sınıfları kullanacağım
using AracKiralama.ViewModels;                                  // ViewModels klasöründeki sınıfları kullanacağım
using AspNetCoreHero.ToastNotification.Abstractions;            // Bildirim servisi (INotyfService) buradan gelir
using AutoMapper;                                               // AutoMapper paketini kullanacağım
using Microsoft.AspNetCore.Authorization;                       // [Authorize] yetki etiketi buradan gelir
using Microsoft.AspNetCore.Mvc;                                 // Controller, View, IActionResult buradan gelir

namespace AracKiralama.Controllers                              // Bu dosya AracKiralama.Controllers grubuna (klasörüne) ait
{
    // Kullanıcı yönetimi. Sadece Admin.
    [Authorize(Roles = "Admin")]                                // Buraya sadece Yönetici girebilir
    public class UserController : Controller                    // Controller'dan kalıtım: View(), RedirectToAction() gibi metotlar buradan gelir
    {
        private readonly UserRepository _userRepository;        // UserRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly RentalRepository _rentalRepository;    // RentalRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IMapper _mapper;                       // IMapper nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly INotyfService _notyf;                  // INotyfService nesnesini saklayan değişken (readonly = sonradan değiştirilemez)

        public UserController(UserRepository userRepository, RentalRepository rentalRepository, IMapper mapper, INotyfService notyf)  // Yapıcı metot: ihtiyaç duyulan nesneleri ASP.NET kendisi verir
        {
            _userRepository = userRepository;                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _rentalRepository = rentalRepository;               // ASP.NET'in verdiği nesneyi değişkende sakla
            _mapper = mapper;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _notyf = notyf;                                     // ASP.NET'in verdiği nesneyi değişkende sakla
        }

        // role = "Uye" -> Müşteriler, role = "Admin" -> Yöneticiler, boş -> hepsi
        public async Task<IActionResult> Index(string? role)    // Kullanıcı listesi. role = Uye ise müşteriler, Admin ise yöneticiler
        {
            var users = await _userRepository.GetAllAsync();    // Tablodaki bütün kayıtları getir
            if (!string.IsNullOrEmpty(role))                    // Bir rol seçildiyse
            {
                users = users.Where(u => u.Role == role).ToList();  // sadece o roldekileri bırak
            }
            ViewBag.Role = role;                                // Seçili rolü sayfaya taşı (başlıkta yazmak için)
            var userModels = _mapper.Map<List<UserModel>>(users);  // Kullanıcıları UserModel listesine çevir

            foreach (var item in userModels)                    // Her kullanıcı için dön
            {
                item.RentalCount = _rentalRepository.Where(r => r.UserId == item.Id).Count();  // Bu kullanıcının kaç kiralaması olduğunu say
            }

            return View(userModels);                            // Sayfayı göster ve userModels verisini sayfaya gönder
        }

        public async Task<IActionResult> Update(int id)         // GET: /Update/3 gibi adreste id=3 gelir, dolu formu göster
        {
            var user = await _userRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (user == null) return NotFound();                // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            return View(_mapper.Map<UserModel>(user));          // Kullanıcıyı UserModel'e çevirip göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Update(UserModel model)  // POST: kullanıcı güncelleme formu gönderildi
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var user = await _userRepository.GetByIdAsync(model.Id);  // Id'si model.Id olan kaydı veritabanından bul (yoksa null)
            if (user == null) return NotFound();                // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            // Son yöneticinin yetkisi alınamaz / pasif yapılamaz
            if (user.Role == "Admin" && (model.Role != "Admin" || !model.IsActive) && AdminCount() < 2)  // Son kalan aktif yönetici, rolünü değiştiremez ya da pasif yapılamaz
            {
                _notyf.Error("Sistemde en az bir aktif yönetici olması gerekir!");  // Sağ altta KIRMIZI hata bildirimi göster
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            user.FullName = model.FullName;                     // Formdan gelen FullName değerini kayda aktar
            user.Email = model.Email;                           // Formdan gelen Email değerini kayda aktar
            user.Phone = model.Phone ?? "";                     // Telefon boşsa boş yazı kaydet (?? = boşsa sağdakini kullan)
            user.TcNo = model.TcNo ?? "";                       // TC No boşsa boş yazı kaydet
            user.LicenseNo = model.LicenseNo ?? "";             // Ehliyet No boşsa boş yazı kaydet
            user.Role = model.Role;                             // Formdan gelen Role değerini kayda aktar
            user.IsActive = model.IsActive;                     // Formdan gelen IsActive değerini kayda aktar
            user.Updated = DateTime.Now;                        // Güncellenme tarihi = şu an
            await _userRepository.UpdateAsync(user);            // Veritabanında GÜNCELLE (UPDATE)

            _notyf.Success("Kullanıcı Güncellendi");            // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        public async Task<IActionResult> Delete(int id)         // GET: "Silmek istediğinize emin misiniz?" sayfası
        {
            var user = await _userRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (user == null) return NotFound();                // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            return View(_mapper.Map<UserModel>(user));          // Kullanıcıyı UserModel'e çevirip göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Delete(UserModel model)  // POST: kullanıcı silme
        {
            var user = await _userRepository.GetByIdAsync(model.Id);  // Id'si model.Id olan kaydı veritabanından bul (yoksa null)
            if (user == null) return NotFound();                // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            if (user.Role == "Admin" && AdminCount() < 2)       // Son kalan yönetici silinemez
            {
                _notyf.Error("Sistemde en az bir yönetici olması gerekir!");  // Sağ altta KIRMIZI hata bildirimi göster
                return RedirectToAction("Index");               // Index sayfasına yönlendir
            }

            if (_rentalRepository.Where(r => r.UserId == user.Id).Any())  // Kiralaması olan kullanıcı silinemez
            {
                _notyf.Error("Kiralama kaydı olan kullanıcı silinemez. Pasif yapabilirsiniz.");  // Sağ altta KIRMIZI hata bildirimi göster
                return RedirectToAction("Index");               // Index sayfasına yönlendir
            }

            await _userRepository.DeleteAsync(model.Id);        // Veritabanından SİL (DELETE)
            _notyf.Success("Kullanıcı Silindi");                // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        private int AdminCount()                                // Aktif yönetici sayısını veren metot
        {
            return _userRepository.Where(u => u.Role == "Admin" && u.IsActive).Count();  // Rolü Admin olan aktif kullanıcıları say
        }
    }
}
