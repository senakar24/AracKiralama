using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class RegisterModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; } = "";

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        public string UserName { get; set; } = "";

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]
        public string Email { get; set; } = "";

        [Display(Name = "Telefon")]
        [Required(ErrorMessage = "Telefon Giriniz!")]
        public string Phone { get; set; } = "";

        [Display(Name = "TC Kimlik No")]
        [Required(ErrorMessage = "TC Kimlik No Giriniz!")]
        [RegularExpression(@"^[1-9][0-9]{10}$", ErrorMessage = "TC Kimlik No 11 haneli olmalıdır!")]
        public string TcNo { get; set; } = "";

        [Display(Name = "Ehliyet No")]
        [Required(ErrorMessage = "Ehliyet No Giriniz!")]
        public string LicenseNo { get; set; } = "";

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        public string Password { get; set; } = "";

        [Display(Name = "Parola Tekrar")]
        [Compare("Password", ErrorMessage = "Parolalar Uyuşmuyor!")]
        public string PasswordConfirm { get; set; } = "";

        [Display(Name = "Fotoğraf")]
        public IFormFile? PhotoFile { get; set; }
    }
}
