using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    public class CategoryModel : BaseModel                      // CategoryModel: sayfada gösterilen/formdan gelen veri. Id, IsActive, Created, Updated BaseModel'den gelir
    {
        [Display(Name = "Kategori Adı")]                        // Formda bu alanın etiketi "Kategori Adı" yazar
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]      // Zorunlu alan. Boş bırakılırsa "Kategori Adı Giriniz!" hatası çıkar
        public string Name { get; set; } = "";                  // Ad

        [Display(Name = "Açıklama")]                            // Formda bu alanın etiketi "Açıklama" yazar
        public string? Description { get; set; }                // Açıklama (? = boş bırakılabilir)

        [Display(Name = "Araç Sayısı")]                         // Formda bu alanın etiketi "Araç Sayısı" yazar
        public int CarCount { get; set; }                       // Araç sayısı (veritabanında yok, ekranda göstermek için hesaplanır)
    }
}
