# DriveGo - Araç Kiralama Portalı

İnternet Programcılığı I dersi proje ödevi. ASP.NET Core MVC (.NET 7) ve SQL Server ile hazırlanmış bir araç kiralama sistemi. Projede genel (müşteri) arayüzü ve yönetim paneli olmak üzere iki ayrı arayüz vardır.

## Kullanılan teknolojiler

- ASP.NET Core MVC (.NET 7), Visual Studio 2022
- Entity Framework Core 7 (Code-First, Migration)
- SQL Server
- Repository deseni (GenericRepository)
- AutoMapper (Entity → ViewModel)
- Cookie tabanlı oturum açma ve rol bazlı yetkilendirme (Yönetici / Çalışan / Müşteri)
- MD5 + tuz ile parola şifreleme (NETCore.Encrypt)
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
| Cookie bazlı oturum ve yetkilendirme | `Program.cs` (AddCookie), `HomeController.Login`, `[Authorize(Roles = ...)]` |
| Yönetici sayfaları | Araç, Marka, Kategori, Şube, Kiralama, Müşteri, Çalışan, Yönetici sayfaları |
| AJAX kullanımı | `Rental/CheckAvailability` (müsaitlik ve fiyat), `Admin/ChartData` (ciro grafiği) |
| GitHub | Bu depo |

## Özellikler

| Bölüm | Açıklama |
|---|---|
| Vitrin (ana sayfa) | Araç kartları, marka / kategori / yakıt / vites filtresi, fiyata göre sıralama, şubeler |
| Kiralamalarım | Müşteri giriş yapınca vitrinde kendi kiralamalarını görür, bekleyen talebini iptal edebilir |
| Araç detay | Araç özellikleri, benzer araçlar, "Hemen Kirala" |
| Giriş | Müşteri / Çalışan / Yönetici giriş türü seçimi |
| Gösterge Paneli | İstatistik kartları, son 6 ayın ciro grafiği (AJAX), bugün teslim edilecek ve iade alınacak araçlar |
| Kiralamalar | Listeleme, duruma göre filtreleme, Onayla / Tamamla / İptal |
| Yeni Kiralama | **AJAX ile müsaitlik ve canlı fiyat kontrolü**, tarih çakışması engeli |
| Araçlar | Fotoğraflı araç yönetimi, "Müsait / Kirada" durumu, aracın kiralama geçmişi ve kazancı |
| Kategoriler, Markalar, Şubeler | Ekle / listele / düzenle / sil (bağlı kayıt varsa silme engellenir) |
| Müşteriler ve Yöneticiler | TC Kimlik / Ehliyet bilgisi, rol değiştirme, pasif yapma, son yöneticiyi koruma |
| Çalışanlar | Şubeye göre çalışan yönetimi, yöneticinin çalışana giriş parolası belirlemesi |

## Yetkiler

| Rol | Görebildiği yerler |
|---|---|
| Yönetici | Bütün yönetim paneli |
| Çalışan | Gösterge paneli, kiralamalar, yeni kiralama, araç listesi |
| Müşteri | Vitrin, kiralama talebi, Kiralamalarım |

## Kurulum

1. `AracKiralama.sln` dosyasını Visual Studio 2022 ile açın.
2. Gerekirse `appsettings.json` içindeki `sqlCon` bağlantı cümlesini kendi SQL Server'ınıza göre düzenleyin (varsayılan: `Data Source=.`).
3. Projeyi çalıştırın (F5). Veritabanı ve örnek veriler ilk çalıştırmada otomatik oluşturulur (`Program.cs` içindeki `Database.Migrate()`).

## Hazır hesaplar (parola: 123456)

| Giriş türü | Kullanıcı adı / E-posta |
|---|---|
| Yönetici | admin |
| Müşteri | uye, ahmet, ayse, mehmet, zeynep, emre |
| Çalışan | hakan.arslan@arackiralama.com |
