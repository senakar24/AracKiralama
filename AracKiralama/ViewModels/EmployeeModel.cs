using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    public class EmployeeModel : BaseModel                      // EmployeeModel: sayfada gösterilen/formdan gelen veri. Id, IsActive, Created, Updated BaseModel'den gelir
    {
        [Display(Name = "Adı Soyadı")]                          // Formda bu alanın etiketi "Adı Soyadı" yazar
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]        // Zorunlu alan. Boş bırakılırsa "Adı Soyadı Giriniz!" hatası çıkar
        public string FullName { get; set; } = "";              // Ad soyad

        [Display(Name = "Görevi")]                              // Formda bu alanın etiketi "Görevi" yazar
        [Required(ErrorMessage = "Görev Seçiniz!")]             // Zorunlu alan. Boş bırakılırsa "Görev Seçiniz!" hatası çıkar
        public string Position { get; set; } = "";              // Görevi (Şube Müdürü, Danışman...)

        [Display(Name = "Telefon")]                             // Formda bu alanın etiketi "Telefon" yazar
        [Required(ErrorMessage = "Telefon Giriniz!")]           // Zorunlu alan. Boş bırakılırsa "Telefon Giriniz!" hatası çıkar
        public string Phone { get; set; } = "";                 // Telefon numarası

        [Display(Name = "E-Posta")]                             // Formda bu alanın etiketi "E-Posta" yazar
        [Required(ErrorMessage = "E-Posta Giriniz!")]           // Zorunlu alan. Boş bırakılırsa "E-Posta Giriniz!" hatası çıkar
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]  // E-posta formatında olmalı (@ içermeli)
        public string Email { get; set; } = "";                 // E-posta adresi

        // Giriş bilgileri (sadece yeni çalışan eklerken formda görünür)
        [Display(Name = "Parola")]                              // Formda bu alanın etiketi "Parola" yazar
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]  // En az 6 karakter olmalı
        public string? Password { get; set; }                   // Parola (veritabanında şifreli saklanır) (? = boş bırakılabilir)

        [Display(Name = "Parola Tekrar")]                       // Formda bu alanın etiketi "Parola Tekrar" yazar
        [Compare("Password", ErrorMessage = "Parolalar Uyuşmuyor!")]  // Password alanıyla aynı olmalı
        public string? PasswordConfirm { get; set; }            // Parola tekrarı (ilk parolayla aynı olmalı) (? = boş bırakılabilir)

        [Display(Name = "İşe Başlama Tarihi")]                  // Formda bu alanın etiketi "İşe Başlama Tarihi" yazar
        [DataType(DataType.Date)]                               // Kutu tarih seçici olarak görünsün
        public DateTime HireDate { get; set; } = DateTime.Today;  // İşe başlama tarihi

        [Display(Name = "Maaş (₺)")]                            // Formda bu alanın etiketi "Maaş (₺)" yazar
        [Required(ErrorMessage = "Maaş Giriniz!")]              // Zorunlu alan. Boş bırakılırsa "Maaş Giriniz!" hatası çıkar
        public decimal Salary { get; set; }                     // Maaş

        [Display(Name = "Şube")]                                // Formda bu alanın etiketi "Şube" yazar
        [Range(1, int.MaxValue, ErrorMessage = "Şube Seçiniz!")]  // Değer bu aralıkta olmalı (0 = seçilmedi demek, kabul edilmez)
        public int LocationId { get; set; }                     // Hangi şubede çalışıyor? (Locations tablosundaki Id)

        [Display(Name = "Şube")]                                // Formda bu alanın etiketi "Şube" yazar
        public string? LocationName { get; set; }   // AutoMapper: Location.Name -> LocationName
    }
}
