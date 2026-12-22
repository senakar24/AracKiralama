# DriveGo - Araç Kiralama Portalı

İnternet Programcılığı I dersi proje ödevi. ASP.NET Core MVC (.NET 7) ve SQL Server ile hazırlanmış bir araç kiralama sistemi. Projede genel (müşteri) arayüzü ve yönetim paneli olmak üzere iki ayrı arayüz vardır.

## Kullanılan teknolojiler

- ASP.NET Core MVC (.NET 7), Visual Studio 2022
- Entity Framework Core 7 (Code-First, Migration)
- SQL Server
- Repository deseni (GenericRepository)
- AutoMapper (Entity → ViewModel)
- ASP.NET Core Identity üyelik sistemi (AspNetUsers, AspNetRoles, parola hash, hesap kilitleme)
- Cookie tabanlı oturum açma ve rol bazlı yetkilendirme (Yönetici / Çalışan / Müşteri), rol yönetimi
- SignalR ile yönetim panelinde canlı bildirimler
- jQuery AJAX
- SB Admin 2 (Bootstrap 4) yönetim paneli şablonu, DataTables, Chart.js
- Notyf bildirimleri

## Ara sınav iş paketleri

| İş paketi | Projede nerede |
|---|---|
| Veritabanının tasarımı | `Models` klasörü, `AppDbContext` (ilişkiler, silme kısıtları, benzersiz alanlar) |
| Model ve ViewModel'ler | `Models` ve `ViewModels` klasörleri |
| Veritabanı bağlantısı ve Migration | `appsettings.json` (sqlCon), `Program.cs`, `Migrations` klasörü |
| Repository yapısı | `Repositories` klasörü (`GenericRepository` + tabloya özel repository'ler) |
| Yönetici paneli tasarımı | `Views/Shared/_LayoutAdmin.cshtml` (SB Admin 2) |
| Cookie bazlı oturum ve yetkilendirme | `Program.cs` (`ConfigureApplicationCookie`, `DriveGoCookie`), `HomeController.Login` (`SignInManager`), `[Authorize(Roles = ...)]` |
| Yönetici sayfaları | Araç, Marka, Kategori, Şube, Kiralama, Müşteri, Çalışan, Yönetici, Rol ve Yorum sayfaları |
| AJAX kullanımı | `Rental/CheckAvailability` (müsaitlik ve fiyat), `Rental/ReturnPreview` (iade ek ücretleri), `Admin/ChartData` (ciro grafiği) |
| GitHub | Bu depo |

## Final iş paketleri

| İş paketi | Projede nerede |
|---|---|
| Kullanıcı arayüzünün tasarımı | `Views/Shared/_LayoutSite.cshtml`, `Views/Home` (vitrin, arama kutusu, araç detay, koşullar, SSS) |
| Kullanıcı sayfalarının kodlanması | `HomeController` (vitrin, rezervasyon sorgulama), `AccountController` (Hesabım, parola değiştir), `RentalController` (kiralama, iptal) |
| Yönetici panelinde SignalR | `Hubs/NotificationHub.cs`, `Views/Shared/_Bildirim.cshtml`, `RentalController` (`IHubContext`) |
| ASP.NET Identity üyelik sistemi | `Models/AppUser.cs`, `Models/AppRole.cs`, `AppDbContext : IdentityDbContext`, `Program.cs` (AddIdentity), `Models/DbSeeder.cs` |
| Rol (yetki) yönetimi | `RoleController` (rol ekle/düzenle/sil), `UserController.Roles` (kullanıcıya rol atama) |

## Özellikler

| Bölüm | Açıklama |
|---|---|
| Vitrin (ana sayfa) | Araç kartları, marka / kategori / yakıt / vites filtresi, fiyata göre sıralama, şubeler |
| Kiralamalarım | Müşteri kendi kiralamalarını görür, detay ve işlem geçmişine bakar, rezervasyonunu iptal eder, tamamlanan kiralamayı değerlendirir |
| Araç detay | Araç özellikleri, kiralama şartları, müşteri puanı ve yorumları, benzer araçlar, "Hemen Kirala" |
| Giriş | Müşteri / Çalışan / Yönetici giriş türü seçimi |
| Gösterge Paneli | İstatistik kartları, şu an kiradaki ve geciken araçlar, son 6 ayın ciro grafiği (AJAX), teslim edilecek ve iade alınacak araçlar |
| Kiralamalar | Listeleme, duruma göre filtreleme (Gecikmede dahil), Onayla / Teslim Et / İade Al / İptal, kiralama detay sayfası |
| Yeni Kiralama | **AJAX ile müsaitlik ve canlı fiyat kontrolü**, tarih çakışması engeli (iadesi geciken araç da dolu sayılır) |
| Araçlar | Fotoğraflı araç yönetimi, "Müsait / Kirada" durumu, aracın kiralama geçmişi ve kazancı |
| Kategoriler, Markalar, Şubeler | Ekle / listele / düzenle / sil (bağlı kayıt varsa silme engellenir) |
| Müşteriler ve Yöneticiler | TC Kimlik / Ehliyet bilgisi, rol değiştirme, pasif yapma, son yöneticiyi koruma |
| Çalışanlar | Şubeye göre çalışan yönetimi, yöneticinin çalışana giriş parolası belirlemesi (Identity hesabı) |
| Arama kutusu | Alış şubesi ve tarih seçince sadece o tarihlerde müsait araçlar listelenir |
| Ek hizmetler | Mini hasar sigortası, ek sürücü, bebek koltuğu, navigasyon (günlük ücret, canlı fiyat dökümü) |
| İndirim | 7 gün ve üzeri kiralamada araç ücretinden %10 indirim |
| Kiralama şartları | Her araçta depozito, günlük km sınırı, minimum yaş ve ehliyet yılı |
| Rezervasyon numarası | Her kiralamaya DG ile başlayan numara, "Rezervasyon Sorgula" sayfası (numara + e-posta) |
| Hesabım | Müşteri / personel kendi bilgilerini ve parolasını değiştirir |
| Rol Yönetimi | Yeni rol ekleme, kullanıcılara onay kutularıyla rol atama |
| Teslim / iade takibi | Onaylandı → Kirada → Tamamlandı. Teslimde ve iadede personel, tarih-saat, km, yakıt (x/8), ekipman kontrolü ve hasar notu kaydedilir |
| İşlem geçmişi | Her kiralamada kim, ne zaman, ne yaptı (RentalLogs tablosu, zaman çizelgesi) |
| İade ek ücretleri | Km aşımı, eksik yakıt (+hizmet bedeli), geç iade, hasar (sigortada muafiyet), özel temizlik; depozitodan düşülür |
| Tek yön ücreti | Farklı şubeye iadede 750 ₺ |
| Sözleşme yazdır | Kiralama sözleşmesi ve teslim/iade tutanağı (yazdırılabilir sayfa) |
| Müşteri yorumları | Tamamlanan kiralamaya 1-5 yıldız ve yorum, araç sayfasında ortalama puan, personel gizleyebilir |
| Ücretsiz iptal | Onaylı rezervasyon alış gününden önce iptal edilebilir |
| Canlı bildirim (SignalR) | Müşteri talep gönderince panelde anında bildirim ve zil rozeti, durum değişince müşteriye bildirim |

## Yetkiler

| Rol | Görebildiği yerler |
|---|---|
| Yönetici | Bütün yönetim paneli (çalışanlar, yöneticiler, rol yönetimi dahil) |
| Çalışan | Gösterge paneli, kiralamalar (onay, teslim, iade), yeni kiralama, araçlar, müşteriler, yorumlar |
| Müşteri | Vitrin, kiralama talebi, Kiralamalarım, kiralama detayı ve sözleşme, değerlendirme, Hesabım |

## Kurulum

1. `AracKiralama.sln` dosyasını Visual Studio 2022 ile açın.
2. Gerekirse `appsettings.json` içindeki `sqlCon` bağlantı cümlesini kendi SQL Server'ınıza göre düzenleyin (varsayılan: `Data Source=.`).
3. Projeyi çalıştırın (F5). `DriveGoDB` veritabanı ilk çalıştırmada otomatik oluşturulur (`Database.Migrate()`). Roller, kullanıcılar, çalışanlar ve örnek kiralamalar `DbSeeder` ile eklenir.

## Hazır hesaplar (parola: 123456)

| Giriş türü | Kullanıcı adı / E-posta |
|---|---|
| Yönetici | admin |
| Müşteri | uye, ahmet, ayse, mehmet, zeynep, emre, can.ozdemir, elif.yildirim ... (toplam 27 müşteri) |
| Çalışan | hakan.arslan@drivego.com (diğer çalışanlar da e-posta adresiyle giriş yapar) |

Rezervasyon sorgulama denemesi: `DG100009` + `uye@drivego.com`

İlk çalıştırmada siteye gerçekçi örnek veriler eklenir: son 6 aya yayılmış yaklaşık 200 kiralama, her araçta müşteri yorumları, şu an kirada olan araçlar, bugün teslim / iade edilecek araçlar ve onay bekleyen talepler.
