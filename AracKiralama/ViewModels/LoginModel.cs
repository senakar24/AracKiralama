using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class LoginModel
    {
        [Display(Name = "Kullanıcı Adı / E-Posta")]
        [Required(ErrorMessage = "Kullanıcı Adı veya E-Posta Giriniz!")]
        public string UserName { get; set; } = "";

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        public string Password { get; set; } = "";

        [Display(Name = "Giriş Türü")]
        public string LoginType { get; set; } = "Musteri";

        [Display(Name = "Beni Hatırla")]
        public bool KeepMe { get; set; }
    }
}
