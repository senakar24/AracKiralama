using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class EmployeePasswordModel
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        public string Password { get; set; } = "";

        [Display(Name = "Yeni Parola Tekrar")]
        [Compare("Password", ErrorMessage = "Parolalar Uyuşmuyor!")]
        public string PasswordConfirm { get; set; } = "";
    }
}
