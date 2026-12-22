using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class EmployeeModel : BaseModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; } = "";

        [Display(Name = "Görevi")]
        [Required(ErrorMessage = "Görev Seçiniz!")]
        public string Position { get; set; } = "";

        [Display(Name = "Telefon")]
        [Required(ErrorMessage = "Telefon Giriniz!")]
        public string Phone { get; set; } = "";

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]
        public string Email { get; set; } = "";

        [Display(Name = "Parola")]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        public string? Password { get; set; }

        [Display(Name = "Parola Tekrar")]
        [Compare("Password", ErrorMessage = "Parolalar Uyuşmuyor!")]
        public string? PasswordConfirm { get; set; }

        [Display(Name = "İşe Başlama Tarihi")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; } = DateTime.Today;

        [Display(Name = "Maaş (₺)")]
        [Required(ErrorMessage = "Maaş Giriniz!")]
        public decimal Salary { get; set; }

        [Display(Name = "Şube")]
        [Range(1, int.MaxValue, ErrorMessage = "Şube Seçiniz!")]
        public int LocationId { get; set; }

        [Display(Name = "Şube")]
        public string? LocationName { get; set; }
    }
}
