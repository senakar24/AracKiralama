using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    public class CarModel : BaseModel                           // CarModel: sayfada gösterilen/formdan gelen veri. Id, IsActive, Created, Updated BaseModel'den gelir
    {
        [Display(Name = "Marka")]                               // Formda bu alanın etiketi "Marka" yazar
        [Required(ErrorMessage = "Marka Seçiniz!")]             // Zorunlu alan. Boş bırakılırsa "Marka Seçiniz!" hatası çıkar
        public int BrandId { get; set; }                        // Hangi markaya ait? (Brands tablosundaki Id) = yabancı anahtar

        [Display(Name = "Marka")]                               // Formda bu alanın etiketi "Marka" yazar
        public string? BrandName { get; set; }                  // Marka adı. AutoMapper Car.Brand.Name'den otomatik doldurur (? = boş bırakılabilir)

        [Display(Name = "Kategori")]                            // Formda bu alanın etiketi "Kategori" yazar
        [Required(ErrorMessage = "Kategori Seçiniz!")]          // Zorunlu alan. Boş bırakılırsa "Kategori Seçiniz!" hatası çıkar
        public int CategoryId { get; set; }                     // Hangi kategoride? (Categories tablosundaki Id) = yabancı anahtar

        [Display(Name = "Kategori")]                            // Formda bu alanın etiketi "Kategori" yazar
        public string? CategoryName { get; set; }               // Kategori adı. AutoMapper Car.Category.Name'den otomatik doldurur (? = boş bırakılabilir)

        [Display(Name = "Model")]                               // Formda bu alanın etiketi "Model" yazar
        [Required(ErrorMessage = "Model Giriniz!")]             // Zorunlu alan. Boş bırakılırsa "Model Giriniz!" hatası çıkar
        public string Model { get; set; } = "";                 // Araç modeli (Clio, Egea...)

        [Display(Name = "Plaka")]                               // Formda bu alanın etiketi "Plaka" yazar
        [Required(ErrorMessage = "Plaka Giriniz!")]             // Zorunlu alan. Boş bırakılırsa "Plaka Giriniz!" hatası çıkar
        public string Plate { get; set; } = "";                 // Plaka

        [Display(Name = "Model Yılı")]                          // Formda bu alanın etiketi "Model Yılı" yazar
        [Range(2000, 2030, ErrorMessage = "Model Yılı 2000-2030 arası olmalıdır!")]  // Değer bu aralıkta olmalı (0 = seçilmedi demek, kabul edilmez)
        public int Year { get; set; } = DateTime.Now.Year;      // Model yılı

        [Display(Name = "Yakıt Türü")]                          // Formda bu alanın etiketi "Yakıt Türü" yazar
        [Required(ErrorMessage = "Yakıt Türü Seçiniz!")]        // Zorunlu alan. Boş bırakılırsa "Yakıt Türü Seçiniz!" hatası çıkar
        public string FuelType { get; set; } = "";              // Yakıt türü (Benzin, Dizel...)

        [Display(Name = "Vites")]                               // Formda bu alanın etiketi "Vites" yazar
        [Required(ErrorMessage = "Vites Türü Seçiniz!")]        // Zorunlu alan. Boş bırakılırsa "Vites Türü Seçiniz!" hatası çıkar
        public string Transmission { get; set; } = "";          // Vites türü (Manuel, Otomatik)

        [Display(Name = "Koltuk Sayısı")]                       // Formda bu alanın etiketi "Koltuk Sayısı" yazar
        [Range(2, 9, ErrorMessage = "Koltuk sayısı 2-9 arası olmalıdır!")]  // Değer bu aralıkta olmalı (0 = seçilmedi demek, kabul edilmez)
        public int Seats { get; set; } = 5;                     // Koltuk sayısı

        [Display(Name = "Günlük Ücret (₺)")]                    // Formda bu alanın etiketi "Günlük Ücret (₺)" yazar
        [Required(ErrorMessage = "Günlük Ücret Giriniz!")]      // Zorunlu alan. Boş bırakılırsa "Günlük Ücret Giriniz!" hatası çıkar
        public decimal DailyPrice { get; set; }                 // Günlük kira ücreti

        [Display(Name = "Açıklama")]                            // Formda bu alanın etiketi "Açıklama" yazar
        public string? Description { get; set; }                // Açıklama (? = boş bırakılabilir)

        public string? PhotoUrl { get; set; }                   // Fotoğraf dosyasının adı (? = boş bırakılabilir)

        [Display(Name = "Fotoğraf")]                            // Formda bu alanın etiketi "Fotoğraf" yazar
        public IFormFile? PhotoFile { get; set; }               // Formdan yüklenen fotoğraf dosyası (veritabanına yazılmaz)

        // Listede "Müsait / Kirada" yazmak için (veritabanında yok, hesaplanır)
        public bool IsRentedNow { get; set; }                   // Araç şu an kirada mı? (ekranda rozet göstermek için)
    }
}
