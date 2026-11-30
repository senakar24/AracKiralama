using System.Reflection;                                        // Projedeki sınıfları otomatik bulmak için (AutoMapper kullanır)
using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using AracKiralama.Repositories;                                // Repositories klasöründeki sınıfları kullanacağım
using AspNetCoreHero.ToastNotification;                         // Notyf bildirim paketini kullanacağım
using AspNetCoreHero.ToastNotification.Extensions;              // Notyf'in UseNotyf() metodu buradan gelir
using Microsoft.AspNetCore.Authentication.Cookies;              // Cookie ile giriş sistemi buradan gelir
using Microsoft.EntityFrameworkCore;                            // EF Core (veritabanı aracı) buradan gelir
using Microsoft.Extensions.FileProviders;                       // Dosya sağlayıcı (PhysicalFileProvider) buradan gelir

var builder = WebApplication.CreateBuilder(args);               // Uygulamayı kurmaya başla. builder = kurucu

// 1) MVC
builder.Services.AddControllersWithViews();                     // MVC yapısını (Controller + View) aç

// 2) Repository'ler (her istekte yeni bir nesne: AddScoped)
builder.Services.AddScoped(typeof(GenericRepository<>));        // GenericRepository'yi her tablo için kullanılabilecek şekilde kaydet
builder.Services.AddScoped<BrandRepository>();                  // BrandRepository'yi kaydet. Bir Controller isterse ASP.NET oluşturup verir (her istekte yeni nesne)
builder.Services.AddScoped<CategoryRepository>();               // CategoryRepository'yi kaydet. Bir Controller isterse ASP.NET oluşturup verir (her istekte yeni nesne)
builder.Services.AddScoped<CarRepository>();                    // CarRepository'yi kaydet. Bir Controller isterse ASP.NET oluşturup verir (her istekte yeni nesne)
builder.Services.AddScoped<LocationRepository>();               // LocationRepository'yi kaydet. Bir Controller isterse ASP.NET oluşturup verir (her istekte yeni nesne)
builder.Services.AddScoped<EmployeeRepository>();               // EmployeeRepository'yi kaydet. Bir Controller isterse ASP.NET oluşturup verir (her istekte yeni nesne)
builder.Services.AddScoped<RentalRepository>();                 // RentalRepository'yi kaydet. Bir Controller isterse ASP.NET oluşturup verir (her istekte yeni nesne)
builder.Services.AddScoped<UserRepository>();                   // UserRepository'yi kaydet. Bir Controller isterse ASP.NET oluşturup verir (her istekte yeni nesne)

// 3) Veritabanı bağlantısı (appsettings.json -> ConnectionStrings:sqlCon)
builder.Services.AddDbContext<AppDbContext>(opt =>              // Veritabanı bağlantısını (AppDbContext) kaydet
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("sqlCon"));  // SQL Server kullan. Bağlantı bilgisini appsettings.json'daki "sqlCon"dan oku
});

// 4) AutoMapper (Entity <-> ViewModel dönüşümü) ve Notyf (bildirim kutuları)
builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());  // AutoMapper'ı aç. Projedeki MapProfile dosyasını kendisi bulur
builder.Services.AddNotyf(config =>                             // Sağ altta çıkan bildirim kutularını (Notyf) aç
{
    config.DurationInSeconds = 5;                               // Bildirim 5 saniye ekranda kalsın
    config.IsDismissable = true;                                // Çarpıya basınca kapanabilsin
    config.Position = NotyfPosition.BottomRight;                // Bildirim sağ altta çıksın
});

// 5) Cookie bazlı oturum açma
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)  // Giriş sistemini aç. Kim olduğun bilgisi cookie'de tutulsun
    .AddCookie(opt =>                                           // Cookie ayarları:
    {
        opt.Cookie.Name = "AracKiralamaCookie";                 // Tarayıcıdaki cookie'nin adı
        opt.ExpireTimeSpan = TimeSpan.FromDays(3);              // Giriş 3 gün geçerli
        opt.LoginPath = "/Home/Login";                          // Giriş yapmamış biri korumalı sayfaya girerse buraya gönder
        opt.LogoutPath = "/Home/Logout";                        // Çıkış adresi
        opt.AccessDeniedPath = "/Home/AccessDenied";            // Yetkisi olmayan girerse "Erişim Engellendi" sayfasına gönder
        opt.SlidingExpiration = false;                          // Kullanıldıkça süre uzamasın
    });

// 6) wwwroot klasörüne fotoğraf kaydetmek için dosya sağlayıcı
builder.Services.AddSingleton<IFileProvider>(new PhysicalFileProvider(Directory.GetCurrentDirectory()));  // Dosya sağlayıcıyı kaydet (proje klasöründeki dosyalara erişmek için)

var app = builder.Build();                                      // Kayıtlar bitti, uygulamayı oluştur

// Uygulama açılırken veritabanına henüz uygulanmamış migration varsa uygular.
// (Paket Yöneticisi Konsolundaki "Update-Database" komutunun yaptığı işin aynısı)
using (var scope = app.Services.CreateScope())                  // Geçici bir çalışma alanı aç (işi bitince kapanır)
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();  // Veritabanı nesnesini al
    db.Database.Migrate();                                      // Uygulanmamış migration varsa veritabanına uygula (Update-Database'in aynısı)
}

if (!app.Environment.IsDevelopment())                           // Geliştirme ortamında DEĞİLSEK (site yayındaysa)
{
    app.UseExceptionHandler("/Home/Error");                     // Hata olursa kullanıcıya /Home/Error sayfasını göster
    app.UseHsts();                                              // Tarayıcıya "bu siteye hep https ile gel" de
}

app.UseHttpsRedirection();                                      // http:// ile gireni https:// adresine yönlendir
app.UseStaticFiles();                                           // wwwroot'taki CSS, JS ve resim dosyalarını sunabil

app.UseRouting();                                               // Adrese bakıp hangi Controller'a gidileceğini bul

app.UseAuthentication(); // Kimsin? (cookie okunur)
app.UseAuthorization();  // Yetkin var mı? ([Authorize] kontrolü)

app.UseNotyf();                                                 // Bildirim kutularını sayfalara ekle

app.MapControllerRoute(                                         // Adres kalıbını tanımla:
    name: "default",                                            // Kalıbın adı
    pattern: "{controller=Home}/{action=Index}/{id?}");         // /Car/Update/3 = CarController > Update metodu, id=3. Adres boşsa Home/Index açılır

app.Run();                                                      // Uygulamayı başlat ve gelen istekleri dinle
