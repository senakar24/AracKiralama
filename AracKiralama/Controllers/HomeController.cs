using System.Security.Claims;                                   // Claim (cookie'deki kullanıcı bilgileri) buradan gelir
using AracKiralama.Helpers;                                     // Helpers klasöründeki yardımcı sınıfları kullanacağım
using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using AracKiralama.Repositories;                                // Repositories klasöründeki sınıfları kullanacağım
using AracKiralama.ViewModels;                                  // ViewModels klasöründeki sınıfları kullanacağım
using AspNetCoreHero.ToastNotification.Abstractions;            // Bildirim servisi (INotyfService) buradan gelir
using AutoMapper;                                               // AutoMapper paketini kullanacağım
using Microsoft.AspNetCore.Authentication;                      // SignInAsync / SignOutAsync (giriş-çıkış) buradan gelir
using Microsoft.AspNetCore.Authentication.Cookies;              // Cookie ile giriş sistemi buradan gelir
using Microsoft.AspNetCore.Mvc;                                 // Controller, View, IActionResult buradan gelir
using Microsoft.AspNetCore.Mvc.Rendering;                       // Açılır liste elemanı (SelectListItem) buradan gelir

namespace AracKiralama.Controllers                              // Bu dosya AracKiralama.Controllers grubuna (klasörüne) ait
{
    // Genel arayüz (vitrin, araç detayı) ve üyelik işlemleri (giriş, kayıt, çıkış).
    // [Authorize] yok: Bu sayfaları herkes görebilir.
    public class HomeController : Controller                    // Controller'dan kalıtım: View(), RedirectToAction() gibi metotlar buradan gelir
    {
        private readonly UserRepository _userRepository;        // UserRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly CarRepository _carRepository;          // CarRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly BrandRepository _brandRepository;      // BrandRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly CategoryRepository _categoryRepository;  // CategoryRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly LocationRepository _locationRepository;  // LocationRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly RentalRepository _rentalRepository;    // RentalRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly EmployeeRepository _employeeRepository;  // EmployeeRepository nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IMapper _mapper;                       // IMapper nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly INotyfService _notyf;                  // INotyfService nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IConfiguration _config;                // IConfiguration nesnesini saklayan değişken (readonly = sonradan değiştirilemez)
        private readonly IWebHostEnvironment _env;              // IWebHostEnvironment nesnesini saklayan değişken (readonly = sonradan değiştirilemez)

        public HomeController(UserRepository userRepository, CarRepository carRepository, BrandRepository brandRepository,  // Yapıcı metot: ihtiyaç duyulan bütün nesneleri ASP.NET kendisi verir
                              CategoryRepository categoryRepository, LocationRepository locationRepository,  // (devamı)
                              RentalRepository rentalRepository, EmployeeRepository employeeRepository, IMapper mapper, INotyfService notyf, IConfiguration config, IWebHostEnvironment env)  // (devamı) config = appsettings.json, env = wwwroot klasörü
        {
            _userRepository = userRepository;                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _carRepository = carRepository;                     // ASP.NET'in verdiği nesneyi değişkende sakla
            _brandRepository = brandRepository;                 // ASP.NET'in verdiği nesneyi değişkende sakla
            _categoryRepository = categoryRepository;           // ASP.NET'in verdiği nesneyi değişkende sakla
            _locationRepository = locationRepository;           // ASP.NET'in verdiği nesneyi değişkende sakla
            _rentalRepository = rentalRepository;               // ASP.NET'in verdiği nesneyi değişkende sakla
            _employeeRepository = employeeRepository;           // ASP.NET'in verdiği nesneyi değişkende sakla
            _mapper = mapper;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _notyf = notyf;                                     // ASP.NET'in verdiği nesneyi değişkende sakla
            _config = config;                                   // ASP.NET'in verdiği nesneyi değişkende sakla
            _env = env;                                         // ASP.NET'in verdiği nesneyi değişkende sakla
        }

        // ================= VİTRİN (Ana sayfa) =================
        // Filtreler formdan GET ile gelir: /?BrandId=1&FuelType=Dizel ...
        public async Task<IActionResult> Index(ShowcaseModel filter)  // Vitrin (ana sayfa). filter = üstteki filtre kutularından gelen seçimler
        {
            var cars = await _carRepository.GetAllWithDetailsAsync();  // Bütün araçları marka ve kategori bilgisiyle getir
            var query = cars.Where(c => c.IsActive);            // Sadece aktif araçlarla başla

            if (filter.BrandId != null)                         // Marka seçildiyse
                query = query.Where(c => c.BrandId == filter.BrandId);  // sadece o markanın araçlarını bırak
            if (filter.CategoryId != null)                      // Kategori seçildiyse
                query = query.Where(c => c.CategoryId == filter.CategoryId);  // sadece o kategorideki araçları bırak
            if (!string.IsNullOrEmpty(filter.FuelType))         // Yakıt türü seçildiyse
                query = query.Where(c => c.FuelType == filter.FuelType);  // sadece o yakıt türündekileri bırak
            if (!string.IsNullOrEmpty(filter.Transmission))     // Vites seçildiyse
                query = query.Where(c => c.Transmission == filter.Transmission);  // sadece o vitestekileri bırak

            // Sıralama
            if (filter.Sort == "artan")                         // "Fiyat artan" seçildiyse
                query = query.OrderBy(c => c.DailyPrice);       // ucuzdan pahalıya sırala
            else if (filter.Sort == "azalan")                   // "Fiyat azalan" seçildiyse
                query = query.OrderByDescending(c => c.DailyPrice);  // pahalıdan ucuza sırala

            filter.Cars = _mapper.Map<List<CarModel>>(query.ToList());  // Kalan araçları CarModel listesine çevirip sayfaya koy

            var brands = await _brandRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            filter.Brands = brands.Where(b => b.IsActive)       // Marka filtresinin açılır listesi:
                .Select(b => new SelectListItem { Text = b.Name, Value = b.Id.ToString() }).ToList();  // aktif markaları liste elemanına çevir

            var categories = await _categoryRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            filter.Categories = categories.Where(k => k.IsActive)  // Kategori filtresinin açılır listesi:
                .Select(k => new SelectListItem { Text = k.Name, Value = k.Id.ToString() }).ToList();  // aktif kategorileri liste elemanına çevir

            var locations = await _locationRepository.GetAllAsync();  // Tablodaki bütün kayıtları getir
            filter.Locations = _mapper.Map<List<LocationModel>>(locations.Where(l => l.IsActive).ToList());  // Şubeler bölümü için aktif şubeler

            // Giriş yapmış normal üye ise kendi kiralamalarını da ana sayfada gösteriyoruz
            if (User.IsInRole("Uye"))                           // Giriş yapan bir MÜŞTERİ ise (Kiralamalarım bölümü için)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");  // Cookie'den müşterinin Id'sini oku, sayıya çevir
                var rentals = await _rentalRepository.GetAllWithDetailsAsync();  // Bütün kiralamaları araç, müşteri ve şube bilgileriyle getir
                var myRentals = rentals.Where(r => r.UserId == userId).ToList();  // Sadece bu müşterinin kiralamalarını al

                filter.MyRentals = _mapper.Map<List<RentalModel>>(myRentals);  // RentalModel listesine çevir
                for (int i = 0; i < myRentals.Count; i++)       // Her kiralama için dön
                {
                    filter.MyRentals[i].CarName = myRentals[i].Car?.Brand?.Name + " " + myRentals[i].Car?.Model;  // Araç adını doldur (Marka + Model)
                    filter.MyRentals[i].Plate = myRentals[i].Car?.Plate;  // Plakayı doldur
                }
            }

            return View(filter);                                // Sayfayı göster ve filter verisini sayfaya gönder
        }

        // ================= Araç detay sayfası =================
        public async Task<IActionResult> CarDetail(int id)      // Vitrindeki aracın detay sayfası
        {
            var car = await _carRepository.GetWithDetailsAsync(id);  // Aracı marka ve kategorisiyle birlikte bul
            if (car == null || !car.IsActive) return NotFound();  // Kayıt bulunamadıysa 404 (bulunamadı) sayfası göster

            // Aynı kategorideki diğer araçlar (benzer araçlar)
            var cars = await _carRepository.GetAllWithDetailsAsync();  // Bütün araçları marka ve kategori bilgisiyle getir
            var similar = cars.Where(c => c.IsActive && c.CategoryId == car.CategoryId && c.Id != car.Id).Take(3).ToList();  // Benzer araçlar: aynı kategoride, kendisi hariç, en fazla 3 tane
            ViewBag.Similar = _mapper.Map<List<CarModel>>(similar);  // Benzer araçları sayfaya taşı

            return View(_mapper.Map<CarModel>(car));            // Aracı CarModel'e çevirip detay sayfasında göster
        }

        // ================= Oturum açma =================
        public IActionResult Login(string? returnUrl)           // GET: giriş sayfası. returnUrl = girişten sonra dönülecek adres
        {
            ViewBag.ReturnUrl = returnUrl;                      // Dönülecek adresi sayfaya taşı
            return View();                                      // Bu metotla aynı adı taşıyan View (.cshtml) sayfasını göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Login(LoginModel model, string? returnUrl)  // POST: giriş formu gönderildi
        {
            ViewBag.ReturnUrl = returnUrl;                      // Dönülecek adresi sayfaya taşı
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var hashedPass = HashPassword(model.Password);      // Girilen parolayı MD5 + tuz ile şifrele (veritabanındakiyle karşılaştırmak için)

            // Cookie'ye yazılacak bilgiler (hangi tablodan giriş yapıldığına göre doldurulur)
            string fullName, id, role, photoUrl;                // Cookie'ye yazılacak 4 bilgi için boş değişkenler

            if (model.LoginType == "Calisan")                   // Giriş türü "Çalışan" seçildiyse
            {
                // ÇALIŞAN GİRİŞİ: Employees tablosundan, e-posta + parola ile
                var employee = _employeeRepository.Where(e => e.Email == model.UserName && e.Password == hashedPass).SingleOrDefault();  // Employees tablosunda e-postası VE şifreli parolası tutan çalışanı bul. Yoksa null
                if (employee == null)                           // Bulunamadıysa (e-posta ya da parola yanlış)
                {
                    _notyf.Error("Çalışan e-posta adresi veya parola geçersizdir!");  // Sağ altta KIRMIZI hata bildirimi göster
                    return View(model);                         // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
                }
                if (!employee.IsActive)                         // Çalışan pasif durumdaysa
                {
                    _notyf.Warning("Bu çalışan hesabı pasif durumdadır.");  // Sağ altta SARI uyarı bildirimi göster
                    return View(model);                         // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
                }
                fullName = employee.FullName;                   // Ad soyadını al
                id = employee.Id.ToString();                    // Id'sini yazıya çevirip al
                role = "Calisan";                               // Rolü Calisan
                photoUrl = "no-img.png";                        // Çalışanlarda fotoğraf yok, varsayılan resim
            }
            else                                                // Değilse (Müşteri ya da Yönetici seçildiyse)
            {
                // MÜŞTERİ veya YÖNETİCİ GİRİŞİ: Users tablosundan, kullanıcı adı + parola ile
                var user = _userRepository.Where(s => s.UserName == model.UserName && s.Password == hashedPass).SingleOrDefault();  // Users tablosunda kullanıcı adı VE şifreli parolası tutan kişiyi bul. Yoksa null
                if (user == null)                               // Bulunamadıysa (kullanıcı adı ya da parola yanlış)
                {
                    _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");  // Sağ altta KIRMIZI hata bildirimi göster
                    return View(model);                         // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
                }

                // Seçilen giriş türü ile hesabın rolü uyuşmalı
                var beklenenRol = model.LoginType == "Yonetici" ? "Admin" : "Uye";  // Yönetici seçildiyse rolü Admin olmalı, değilse Uye olmalı
                if (user.Role != beklenenRol)                   // Hesabın rolü seçilen giriş türüyle uyuşmuyorsa
                {
                    _notyf.Error(model.LoginType == "Yonetici"  // Sağ altta KIRMIZI hata bildirimi göster
                        ? "Bu hesap bir yönetici hesabı değil. Müşteri girişini seçiniz."  // Yönetici seçildiyse bu mesaj
                        : "Bu hesap bir müşteri hesabı değil. Yönetici girişini seçiniz.");  // Müşteri seçildiyse bu mesaj
                    return View(model);                         // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
                }
                if (!user.IsActive)                             // Üyelik pasif durumdaysa
                {
                    _notyf.Warning("Üyeliğiniz pasif durumdadır. Yönetici ile iletişime geçiniz.");  // Sağ altta SARI uyarı bildirimi göster
                    return View(model);                         // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
                }
                fullName = user.FullName;                       // Ad soyadını al
                id = user.Id.ToString();                        // Id'sini yazıya çevirip al
                role = user.Role;                               // Rolünü al (Admin ya da Uye)
                photoUrl = user.PhotoUrl;                       // Fotoğrafını al
            }

            // Claim: Cookie içinde saklanan kullanıcı bilgileri
            List<Claim> claims = new List<Claim>()              // Claim listesi = cookie'de saklanacak bilgi kartları
            {
                new Claim(ClaimTypes.Name, fullName),           // Adı (sağ üstte görünür)
                new Claim(ClaimTypes.NameIdentifier, id),       // Id'si (kiralamalarını bulmak için)
                new Claim(ClaimTypes.Role, role),          // Admin, Calisan ya da Uye
                new Claim("PhotoUrl", photoUrl),                // Profil fotoğrafı
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);  // Bilgi kartlarını bir kimlikte topla (kimlik kartı gibi)
            var principal = new ClaimsPrincipal(identity);      // Kimliğin sahibi olan kullanıcı
            var properties = new AuthenticationProperties()     // Giriş ayarları:
            {
                AllowRefresh = true,                            // Süresi yenilenebilsin
                IsPersistent = model.KeepMe   // "Beni Hatırla" seçilirse tarayıcı kapansa da oturum kalır
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);  // GİRİŞ YAP: cookie oluştur ve tarayıcıya gönder

            _notyf.Success("Hoş geldiniz " + fullName);         // Sağ altta YEŞİL başarı bildirimi göster

            // Giriş yapmadan önce gitmek istediği sayfa varsa oraya dön (örn: Hemen Kirala)
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))  // Gitmek istediği bir sayfa varsa VE o adres bizim sitemizdeyse
                return Redirect(returnUrl);                     // O sayfaya geri dön

            // Yönetici ve çalışan panele, müşteri vitrine gider
            if (role == "Admin" || role == "Calisan")           // Yönetici ya da çalışansa (|| = veya)
                return RedirectToAction("Index", "Admin");      // AdminController'daki Index sayfasına yönlendir

            return RedirectToAction("Index", "Home");           // HomeController'daki Index sayfasına yönlendir
        }

        // ================= Kayıt olma =================
        public IActionResult Register()                         // GET: boş kayıt formunu göster
        {
            return View();                                      // Bu metotla aynı adı taşıyan View (.cshtml) sayfasını göster
        }

        [HttpPost]                                              // Bu metot sadece form GÖNDERİLİNCE (POST) çalışır
        public async Task<IActionResult> Register(RegisterModel model)  // POST: kayıt formu gönderildi
        {
            if (!ModelState.IsValid)                            // Formda kurala uymayan alan varsa ([Required] vb.)
            {
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            if (_userRepository.Where(s => s.UserName == model.UserName).Any())  // Bu kullanıcı adıyla kayıtlı biri var mı?
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");  // Sağ altta KIRMIZI hata bildirimi göster
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }
            if (_userRepository.Where(s => s.Email == model.Email).Any())  // Bu e-postayla kayıtlı biri var mı?
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");  // Sağ altta KIRMIZI hata bildirimi göster
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }
            if (_userRepository.Where(s => s.TcNo == model.TcNo).Any())  // Bu TC No ile kayıtlı biri var mı?
            {
                _notyf.Error("Girilen TC Kimlik No ile kayıtlı bir üye var!");  // Sağ altta KIRMIZI hata bildirimi göster
                return View(model);                             // Formu, girilen bilgiler ve hata mesajlarıyla birlikte geri göster
            }

            var photoUrl = "no-img.png";                        // Varsayılan profil resmi
            if (model.PhotoFile != null)                        // Formdan fotoğraf yüklendiyse
            {
                photoUrl = FileHelper.SavePhoto(model.PhotoFile, _env.WebRootPath, "userPhotos");  // Fotoğrafı wwwroot/userPhotos klasörüne kaydet, dosya adını al
            }

            var user = new User();                              // Boş bir User nesnesi oluştur
            user.FullName = model.FullName;                     // Formdan gelen FullName değerini kayda aktar
            user.UserName = model.UserName;                     // Formdan gelen UserName değerini kayda aktar
            user.Email = model.Email;                           // Formdan gelen Email değerini kayda aktar
            user.Phone = model.Phone;                           // Formdan gelen Phone değerini kayda aktar
            user.TcNo = model.TcNo;                             // Formdan gelen TcNo değerini kayda aktar
            user.LicenseNo = model.LicenseNo;                   // Formdan gelen LicenseNo değerini kayda aktar
            user.Password = HashPassword(model.Password);       // Parolayı ŞİFRELEYİP kaydet (düz haliyle asla saklanmaz)
            user.PhotoUrl = photoUrl;                           // Fotoğraf dosyasının adını kaydet
            user.Role = "Uye";           // Yeni kayıt olan herkes normal üyedir
            user.IsActive = true;                               // Kayıt aktif olarak başlasın
            user.Created = DateTime.Now;                        // Eklenme tarihi = şu an
            user.Updated = DateTime.Now;                        // Güncellenme tarihi = şu an
            await _userRepository.AddAsync(user);               // Veritabanına EKLE (INSERT)

            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız.");  // Sağ altta YEŞİL başarı bildirimi göster
            return RedirectToAction("Login");                   // Login sayfasına yönlendir
        }

        public async Task<IActionResult> Logout()               // Çıkış
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);  // Cookie'yi sil: artık giriş yapmamış sayılır
            return RedirectToAction("Index");                   // Index sayfasına yönlendir
        }

        public IActionResult AccessDenied()                     // Yetkisi olmayan sayfaya girmeye çalışınca açılan sayfa
        {
            return View();                                      // Bu metotla aynı adı taşıyan View (.cshtml) sayfasını göster
        }

        public IActionResult Error()                            // Hata sayfası
        {
            return View();                                      // Bu metotla aynı adı taşıyan View (.cshtml) sayfasını göster
        }

        private string HashPassword(string password)            // Parolayı şifreleyen yardımcı metot
        {
            var salt = _config.GetValue<string>("AppSettings:MD5Salt") ?? "";  // Tuzu appsettings.json'dan oku (AppSettings > MD5Salt). Yoksa boş
            return PasswordHelper.MD5Hash(password, salt);      // PasswordHelper ile parola + tuzu MD5'le şifrele
        }
    }
}
