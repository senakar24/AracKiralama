using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class BrandModel : BaseModel
    {
        [Display(Name = "Marka Adı")]
        [Required(ErrorMessage = "Marka Adı Giriniz!")]
        public string Name { get; set; } = "";

        [Display(Name = "Araç Sayısı")]
        public int CarCount { get; set; }
    }
}
