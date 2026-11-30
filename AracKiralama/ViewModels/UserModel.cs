using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    public class UserModel : BaseModel                          // UserModel: sayfada gösterilen/formdan gelen veri. Id, IsActive, Created, Updated BaseModel'den gelir
    {
        [Display(Name = "Adı Soyadı")]                          // Formda bu alanın etiketi "Adı Soyadı" yazar
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]        // Zorunlu alan. Boş bırakılırsa "Adı Soyadı Giriniz!" hatası çıkar
        public string FullName { get; set; } = "";              // Ad soyad

        [Display(Name = "Kullanıcı Adı")]                       // Formda bu alanın etiketi "Kullanıcı Adı" yazar
        public string UserName { get; set; } = "";              // Kullanıcı adı

        [Display(Name = "E-Posta")]                             // Formda bu alanın etiketi "E-Posta" yazar
        [Required(ErrorMessage = "E-Posta Giriniz!")]           // Zorunlu alan. Boş bırakılırsa "E-Posta Giriniz!" hatası çıkar
        public string Email { get; set; } = "";                 // E-posta adresi

        [Display(Name = "Telefon")]                             // Formda bu alanın etiketi "Telefon" yazar
        public string? Phone { get; set; }                      // Telefon numarası (? = boş bırakılabilir)

        [Display(Name = "TC Kimlik No")]                        // Formda bu alanın etiketi "TC Kimlik No" yazar
        public string? TcNo { get; set; }                       // TC Kimlik numarası (? = boş bırakılabilir)

        [Display(Name = "Ehliyet No")]                          // Formda bu alanın etiketi "Ehliyet No" yazar
        public string? LicenseNo { get; set; }                  // Ehliyet numarası (? = boş bırakılabilir)

        [Display(Name = "Yetki")]                               // Formda bu alanın etiketi "Yetki" yazar
        public string Role { get; set; } = "Uye";               // Rol: Admin (yönetici) ya da Uye (müşteri)

        public string? PhotoUrl { get; set; }                   // Fotoğraf dosyasının adı (? = boş bırakılabilir)

        [Display(Name = "Kiralama Sayısı")]                     // Formda bu alanın etiketi "Kiralama Sayısı" yazar
        public int RentalCount { get; set; }                    // Kiralama sayısı (ekranda göstermek için hesaplanır)
    }
}
