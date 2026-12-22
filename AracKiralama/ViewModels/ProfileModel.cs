using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class ProfileModel
    {
        [Display(Name = "Kullanıcı Adı")]
        public string? UserName { get; set; }

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; } = "";

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]
        public string Email { get; set; } = "";

        [Display(Name = "Telefon")]
        public string? Phone { get; set; }

        [Display(Name = "Ehliyet No")]
        public string? LicenseNo { get; set; }

        public string? PhotoUrl { get; set; }

        [Display(Name = "Yeni Fotoğraf")]
        public IFormFile? PhotoFile { get; set; }

        public int RentalCount { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class ChangePasswordModel
    {
        [Display(Name = "Mevcut Parola")]
        [Required(ErrorMessage = "Mevcut Parolanızı Giriniz!")]
        public string OldPassword { get; set; } = "";

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Yeni Parola Giriniz!")]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        public string NewPassword { get; set; } = "";

        [Display(Name = "Yeni Parola Tekrar")]
        [Compare("NewPassword", ErrorMessage = "Parolalar Uyuşmuyor!")]
        public string NewPasswordConfirm { get; set; } = "";
    }

    public class ReservationQueryModel
    {
        [Display(Name = "Rezervasyon No")]
        [Required(ErrorMessage = "Rezervasyon Numarası Giriniz!")]
        public string Code { get; set; } = "";

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Adresinizi Giriniz!")]
        public string Email { get; set; } = "";

        public RentalModel? Result { get; set; }
        public bool Searched { get; set; }
    }
}
