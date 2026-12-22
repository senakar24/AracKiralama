using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class LocationModel : BaseModel
    {
        [Display(Name = "Şube Adı")]
        [Required(ErrorMessage = "Şube Adı Giriniz!")]
        public string Name { get; set; } = "";

        [Display(Name = "Şehir")]
        [Required(ErrorMessage = "Şehir Giriniz!")]
        public string City { get; set; } = "";

        [Display(Name = "Adres")]
        [Required(ErrorMessage = "Adres Giriniz!")]
        public string Address { get; set; } = "";

        [Display(Name = "Telefon")]
        [Required(ErrorMessage = "Telefon Giriniz!")]
        public string Phone { get; set; } = "";
    }
}
