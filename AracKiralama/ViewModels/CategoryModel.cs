using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class CategoryModel : BaseModel
    {
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]
        public string Name { get; set; } = "";

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Araç Sayısı")]
        public int CarCount { get; set; }
    }
}
