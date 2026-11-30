using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    public class BrandModel : BaseModel                         // BrandModel: sayfada gösterilen/formdan gelen veri. Id, IsActive, Created, Updated BaseModel'den gelir
    {
        [Display(Name = "Marka Adı")]                           // Formda bu alanın etiketi "Marka Adı" yazar
        [Required(ErrorMessage = "Marka Adı Giriniz!")]         // Zorunlu alan. Boş bırakılırsa "Marka Adı Giriniz!" hatası çıkar
        public string Name { get; set; } = "";                  // Ad

        [Display(Name = "Araç Sayısı")]                         // Formda bu alanın etiketi "Araç Sayısı" yazar
        public int CarCount { get; set; }                       // Araç sayısı (veritabanında yok, ekranda göstermek için hesaplanır)
    }
}
