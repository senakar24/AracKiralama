using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    public class RegisterModel                                  // RegisterModel adında bir sınıf (kalıp) tanımlıyorum
    {
        [Display(Name = "Adı Soyadı")]                          // Formda bu alanın etiketi "Adı Soyadı" yazar
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]        // Zorunlu alan. Boş bırakılırsa "Adı Soyadı Giriniz!" hatası çıkar
        public string FullName { get; set; } = "";              // Ad soyad

        [Display(Name = "Kullanıcı Adı")]                       // Formda bu alanın etiketi "Kullanıcı Adı" yazar
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]     // Zorunlu alan. Boş bırakılırsa "Kullanıcı Adı Giriniz!" hatası çıkar
        public string UserName { get; set; } = "";              // Kullanıcı adı

        [Display(Name = "E-Posta")]                             // Formda bu alanın etiketi "E-Posta" yazar
        [Required(ErrorMessage = "E-Posta Giriniz!")]           // Zorunlu alan. Boş bırakılırsa "E-Posta Giriniz!" hatası çıkar
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]  // E-posta formatında olmalı (@ içermeli)
        public string Email { get; set; } = "";                 // E-posta adresi

        [Display(Name = "Telefon")]                             // Formda bu alanın etiketi "Telefon" yazar
        [Required(ErrorMessage = "Telefon Giriniz!")]           // Zorunlu alan. Boş bırakılırsa "Telefon Giriniz!" hatası çıkar
        public string Phone { get; set; } = "";                 // Telefon numarası

        [Display(Name = "TC Kimlik No")]                        // Formda bu alanın etiketi "TC Kimlik No" yazar
        [Required(ErrorMessage = "TC Kimlik No Giriniz!")]      // Zorunlu alan. Boş bırakılırsa "TC Kimlik No Giriniz!" hatası çıkar
        [RegularExpression(@"^[1-9][0-9]{10}$", ErrorMessage = "TC Kimlik No 11 haneli olmalıdır!")]  // Girilen değer bu kalıba uymalı (aksi halde hata mesajı çıkar)
        public string TcNo { get; set; } = "";                  // TC Kimlik numarası

        [Display(Name = "Ehliyet No")]                          // Formda bu alanın etiketi "Ehliyet No" yazar
        [Required(ErrorMessage = "Ehliyet No Giriniz!")]        // Zorunlu alan. Boş bırakılırsa "Ehliyet No Giriniz!" hatası çıkar
        public string LicenseNo { get; set; } = "";             // Ehliyet numarası

        [Display(Name = "Parola")]                              // Formda bu alanın etiketi "Parola" yazar
        [Required(ErrorMessage = "Parola Giriniz!")]            // Zorunlu alan. Boş bırakılırsa "Parola Giriniz!" hatası çıkar
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]  // En az 6 karakter olmalı
        public string Password { get; set; } = "";              // Parola (veritabanında şifreli saklanır)

        [Display(Name = "Parola Tekrar")]                       // Formda bu alanın etiketi "Parola Tekrar" yazar
        [Compare("Password", ErrorMessage = "Parolalar Uyuşmuyor!")]  // Password alanıyla aynı olmalı
        public string PasswordConfirm { get; set; } = "";       // Parola tekrarı (ilk parolayla aynı olmalı)

        [Display(Name = "Fotoğraf")]                            // Formda bu alanın etiketi "Fotoğraf" yazar
        public IFormFile? PhotoFile { get; set; }               // Formdan yüklenen fotoğraf dosyası (veritabanına yazılmaz)
    }
}
