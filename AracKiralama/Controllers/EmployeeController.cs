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
    // Çalışan (personel) işlemleri. Sadece Admin.
    [Authorize(Roles = "Admin")]                                // Buraya sadece Yönetici girebilir
    public class EmployeeController : Controller                // Controller'dan kalıtım: View(), RedirectToAction() gibi metotlar buradan gelir
    {
        private readonly EmployeeRepository _employeeRepository;  // EmployeeRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly LocationRepository _locationRepository;  // LocationRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IMapper _mapper;                       // IMapper nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly INotyfService _notyf;                  // INotyfService nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IConfiguration _config;                // IConfiguration nesnesini saklayan değişken (readonly = sonradan değiştirilemez)

        public EmployeeController(EmployeeRepository employeeRepository, LocationRepository locationRepository, IMapper mapper, INotyfService notyf, IConfiguration config)  // Yapıcı metot. config = appsettings.json'u okumak için (parola tuzu orada)
        {
            _config = config;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _employeeRepository = employeeRepository;           // ASP.NET'in verdiği nesneyi değişkende sakla
            _locationRepository = locationRepository;           // ASP.NET'in verdiği nesneyi değişkende sakla
            _mapper = mapper;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _notyf = notyf;                                     // ASP.NET'in verdiği nesneyi değişkende sakla
        }

        public async Task<IActionResult> Index()                // LİSTELE: /Employee/Index sayfası
        {
            var employees = await _employeeRepository.GetAllWithLocationAsync();  // Bütün çalışanları şube bilgisiyle getir
            return View(_mapper.Map<List<EmployeeModel>>(employees));   // LocationName otomatik dolar
        }

        public async Task<IActionResult> Add()                  // GET: boş ekleme formunu göster
        {
            await LoadDropDowns();                              // Formdaki açılır listeleri (dropdown) doldur
            return View(new EmployeeModel { IsActive = true });  // "Aktif" kutusu işaretli boş form göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Add(EmployeeModel form)  // POST: çalışan ekleme formu gönderildi
        {
            // Yeni çalışanın giriş yapabilmesi için parola zorunlu
            if (string.IsNullOrEmpty(form.Password))            // Parola boş bırakıldıysa
            {
                ModelState.AddModelError("Password", "Çalışanın giriş yapabilmesi için parola belirleyiniz!");  // Parola kutusunun altına hata mesajı ekle
            }

            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                await LoadDropDowns();                          // Formdaki açılır listeleri (dropdown) doldur
                return View(form);                              // Sayfayı göster ve form verisini sayfaya gönder
            }

            if (_employeeRepository.Where(e => e.Email == form.Email).Any())  // Bu e-postayla kayıtlı çalışan var mı?
            {
                _notyf.Error("Bu e-posta adresiyle kayıtlı bir çalışan var!");  // Sağ altta KIRMIZI hata bildirimi göster
                await LoadDropDowns();                          // Formdaki açılır listeleri (dropdown) doldur
                return View(form);                              // Sayfayı göster ve form verisini sayfaya gönder
            }

            var employee = new Employee();                      // Boş bir Employee nesnesi oluştur
            employee.FullName = form.FullName;                  // Formdan gelen adı soyadı kayda aktar
            employee.Position = form.Position;                  // Görevini aktar
            employee.Phone = form.Phone;                        // Telefonunu aktar
            employee.Email = form.Email;                        // E-postasını aktar (çalışan bununla giriş yapar)
            employee.Password = HashPassword(form.Password!);   // Parolayı şifreleyerek kaydediyoruz
            employee.HireDate = form.HireDate;                  // İşe başlama tarihini aktar
            employee.Salary = form.Salary;                      // Maaşını aktar
            employee.LocationId = form.LocationId;              // Şubesini aktar
            employee.IsActive = form.IsActive;                  // Aktif/pasif durumunu aktar
            employee.Created = DateTime.Now;                    // Eklenme tarihi = şu an
            employee.Updated = DateTime.Now;                    // Güncellenme tarihi = şu an
            await _employeeRepository.AddAsync(employee);       // Veritabanına EKLE (INSERT)

            _notyf.Success("Çalışan Eklendi");                  // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        public async Task<IActionResult> Update(int id)         // GET: /Update/3 gibi adreste id=3 gelir, dolu formu göster
        {
            var employee = await _employeeRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (employee == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            await LoadDropDowns();                              // Formdaki açılır listeleri (dropdown) doldur
            var model = _mapper.Map<EmployeeModel>(employee);   // Çalışanı EmployeeModel'e çevir
            model.Password = null;   // Şifreli parolayı forma göndermiyoruz
            return View(model);                                 // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Update(EmployeeModel form)  // POST: çalışan güncelleme formu gönderildi
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                await LoadDropDowns();                          // Formdaki açılır listeleri (dropdown) doldur
                return View(form);                              // Sayfayı göster ve form verisini sayfaya gönder
            }

            var employee = await _employeeRepository.GetByIdAsync(form.Id);  // Id'si form.Id olan kaydı veritabanından bul (yoksa null)
            if (employee == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            employee.FullName = form.FullName;                  // Formdan gelen adı soyadı kayda aktar
            employee.Position = form.Position;                  // Görevini aktar
            employee.Phone = form.Phone;                        // Telefonunu aktar
            employee.Email = form.Email;                        // E-postasını aktar (çalışan bununla giriş yapar)
            employee.HireDate = form.HireDate;                  // İşe başlama tarihini aktar
            employee.Salary = form.Salary;                      // Maaşını aktar
            employee.LocationId = form.LocationId;              // Şubesini aktar
            employee.IsActive = form.IsActive;                  // Aktif/pasif durumunu aktar
            employee.Updated = DateTime.Now;                    // Güncellenme tarihi = şu an
            await _employeeRepository.UpdateAsync(employee);    // Veritabanında GÜNCELLE (UPDATE)

            _notyf.Success("Çalışan Güncellendi");              // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        // ---------------- Çalışanın şifresini belirleme ----------------
        public async Task<IActionResult> Password(int id)       // GET: çalışanın parolasını belirleme sayfası
        {
            var employee = await _employeeRepository.GetByIdAsync(id);  // Id'si id olan kaydı veritabanından bul (yoksa null)
            if (employee == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            var model = new EmployeePasswordModel { Id = employee.Id, FullName = employee.FullName, Email = employee.Email };  // Sayfaya çalışanın Id, ad ve e-postasını gönder
            return View(model);                                 // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Password(EmployeePasswordModel form)  // POST: yeni parola gönderildi
        {
            var employee = await _employeeRepository.GetByIdAsync(form.Id);  // Id'si form.Id olan kaydı veritabanından bul (yoksa null)
            if (employee == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                form.FullName = employee.FullName;              // Hata olursa sayfada adı görünsün diye geri doldur
                form.Email = employee.Email;                    // E-postayı da geri doldur
                return View(form);                              // Sayfayı göster ve form verisini sayfaya gönder
            }

            employee.Password = HashPassword(form.Password);    // Yeni parolayı ŞİFRELEYİP kaydet
            employee.Updated = DateTime.Now;                    // Güncellenme tarihi = şu an
            await _employeeRepository.UpdateAsync(employee);    // Veritabanında GÜNCELLE (UPDATE)

            _notyf.Success(employee.FullName + " için yeni parola kaydedildi.");  // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        public async Task<IActionResult> Delete(int id)         // GET: "Silmek istediğinize emin misiniz?" sayfası
        {
            var employees = await _employeeRepository.GetAllWithLocationAsync();  // Bütün çalışanları şube bilgisiyle getir
            var employee = employees.FirstOrDefault(e => e.Id == id);  // Listeden Id'si eşleşen çalışanı bul (yoksa null)
            if (employee == null) return NotFound();            // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            return View(_mapper.Map<EmployeeModel>(employee));  // Çalışanı ViewModel'e çevirip sayfada göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Delete(EmployeeModel form)  // POST: çalışan silme
        {
            await _employeeRepository.DeleteAsync(form.Id);     // Veritabanından SİL (DELETE)
            _notyf.Success("Çalışan Silindi");                  // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        private string HashPassword(string password)            // Parolayı şifreleyen yardımcı metot
        {
            var salt = _config.GetValue<string>("AppSettings:MD5Salt") ?? "";  // Tuzu appsettings.json'dan oku (AppSettings > MD5Salt). Yoksa boş
            return PasswordHelper.MD5Hash(password, salt);      // PasswordHelper ile parola + tuzu MD5'le şifrele
        }

        // Formdaki açılır listeler (şube ve görev)
        private async Task LoadDropDowns()                      // Formdaki açılır listeleri (dropdown) dolduran yardımcı metot
        {
            var locations = await _locationRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            ViewBag.Locations = locations.Where(l => l.IsActive).Select(l => new SelectListItem  // Aktif şubeleri açılır liste elemanına çevir:
            {
                Text = l.Name,                                  // Görünen yazı = şube adı
                Value = l.Id.ToString()                         // Gönderilen değer = şube Id'si
            }).ToList();                                        // Listeye çevir

            ViewBag.Positions = new SelectList(new[] { "Şube Müdürü", "Satış Danışmanı", "Teslim Görevlisi", "Teknisyen", "Muhasebe" });  // Görev seçenekleri
        }
    }
}
