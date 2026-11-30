using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    public class LocationModel : BaseModel                      // LocationModel: sayfada gösterilen/formdan gelen veri. Id, IsActive, Created, Updated BaseModel'den gelir
    {
        [Display(Name = "Şube Adı")]                            // Formda bu alanın etiketi "Şube Adı" yazar
        [Required(ErrorMessage = "Şube Adı Giriniz!")]          // Zorunlu alan. Boş bırakılırsa "Şube Adı Giriniz!" hatası çıkar
        public string Name { get; set; } = "";                  // Ad

        [Display(Name = "Şehir")]                               // Formda bu alanın etiketi "Şehir" yazar
        [Required(ErrorMessage = "Şehir Giriniz!")]             // Zorunlu alan. Boş bırakılırsa "Şehir Giriniz!" hatası çıkar
        public string City { get; set; } = "";                  // Şehir

        [Display(Name = "Adres")]                               // Formda bu alanın etiketi "Adres" yazar
        [Required(ErrorMessage = "Adres Giriniz!")]             // Zorunlu alan. Boş bırakılırsa "Adres Giriniz!" hatası çıkar
        public string Address { get; set; } = "";               // Adres

        [Display(Name = "Telefon")]                             // Formda bu alanın etiketi "Telefon" yazar
        [Required(ErrorMessage = "Telefon Giriniz!")]           // Zorunlu alan. Boş bırakılırsa "Telefon Giriniz!" hatası çıkar
        public string Phone { get; set; } = "";                 // Telefon numarası
    }
}
