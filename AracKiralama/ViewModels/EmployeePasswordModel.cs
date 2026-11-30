using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    // Yöneticinin bir çalışanın şifresini belirlediği form
    public class EmployeePasswordModel                          // EmployeePasswordModel adında bir sınıf (kalıp) tanımlıyorum
    {
        public int Id { get; set; }                             // Kayıt numarası (birincil anahtar). Veritabanı otomatik verir
        public string? FullName { get; set; }                   // Ad soyad (? = boş bırakılabilir)
        public string? Email { get; set; }                      // E-posta adresi (? = boş bırakılabilir)

        [Display(Name = "Yeni Parola")]                         // Formda bu alanın etiketi "Yeni Parola" yazar
        [Required(ErrorMessage = "Parola Giriniz!")]            // Zorunlu alan. Boş bırakılırsa "Parola Giriniz!" hatası çıkar
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]  // En az 6 karakter olmalı
        public string Password { get; set; } = "";              // Parola (veritabanında şifreli saklanır)

        [Display(Name = "Yeni Parola Tekrar")]                  // Formda bu alanın etiketi "Yeni Parola Tekrar" yazar
        [Compare("Password", ErrorMessage = "Parolalar Uyuşmuyor!")]  // Password alanıyla aynı olmalı
        public string PasswordConfirm { get; set; } = "";       // Parola tekrarı (ilk parolayla aynı olmalı)
    }
}
