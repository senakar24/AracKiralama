using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    public class LoginModel                                     // LoginModel adında bir sınıf (kalıp) tanımlıyorum
    {
        [Display(Name = "Kullanıcı Adı / E-Posta")]             // Formda bu alanın etiketi "Kullanıcı Adı / E-Posta" yazar
        [Required(ErrorMessage = "Kullanıcı Adı veya E-Posta Giriniz!")]  // Zorunlu alan. Boş bırakılırsa "Kullanıcı Adı veya E-Posta Giriniz!" hatası çıkar
        public string UserName { get; set; } = "";              // Kullanıcı adı

        [Display(Name = "Parola")]                              // Formda bu alanın etiketi "Parola" yazar
        [Required(ErrorMessage = "Parola Giriniz!")]            // Zorunlu alan. Boş bırakılırsa "Parola Giriniz!" hatası çıkar
        public string Password { get; set; } = "";              // Parola (veritabanında şifreli saklanır)

        // Giriş türü: "Musteri", "Calisan" ya da "Yonetici"
        [Display(Name = "Giriş Türü")]                          // Formda bu alanın etiketi "Giriş Türü" yazar
        public string LoginType { get; set; } = "Musteri";      // Giriş türü: Musteri, Calisan ya da Yonetici

        [Display(Name = "Beni Hatırla")]                        // Formda bu alanın etiketi "Beni Hatırla" yazar
        public bool KeepMe { get; set; }                        // "Beni Hatırla" kutusu işaretli mi?
    }
}
