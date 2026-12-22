using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class UserModel : BaseModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; } = "";

        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = "";

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]
        public string Email { get; set; } = "";

        [Display(Name = "Telefon")]
        public string? Phone { get; set; }

        [Display(Name = "TC Kimlik No")]
        public string? TcNo { get; set; }

        [Display(Name = "Ehliyet No")]
        public string? LicenseNo { get; set; }

        [Display(Name = "Roller")]
        public List<string> Roles { get; set; } = new();

        public string? PhotoUrl { get; set; }

        [Display(Name = "Kiralama Sayısı")]
        public int RentalCount { get; set; }
    }
}
