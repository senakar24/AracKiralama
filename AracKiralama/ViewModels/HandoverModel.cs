using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class DeliverModel
    {
        public int Id { get; set; }

        [Display(Name = "Teslim Km")]
        public int Km { get; set; }

        [Display(Name = "Yakıt Seviyesi")]
        public int Fuel { get; set; } = 8;

        [Display(Name = "Kontrol Edilen Ekipmanlar")]
        public List<string>? Checklist { get; set; }

        [Display(Name = "Mevcut Hasar / Not")]
        public string? Note { get; set; }
    }

    public class ReturnModel
    {
        public int Id { get; set; }

        [Display(Name = "İade Km")]
        public int Km { get; set; }

        [Display(Name = "Yakıt Seviyesi")]
        public int Fuel { get; set; } = 8;

        [Display(Name = "Hasar Bedeli (₺)")]
        public decimal DamageFee { get; set; }

        [Display(Name = "Özel Temizlik Gerekli")]
        public bool Cleaning { get; set; }

        [Display(Name = "İade Notu")]
        public string? Note { get; set; }
    }

    public class ReviewModel
    {
        public int RentalId { get; set; }

        [Display(Name = "Puan")]
        [Range(1, 5, ErrorMessage = "1 ile 5 arasında puan veriniz!")]
        public int Rating { get; set; }

        [Display(Name = "Yorumunuz")]
        [StringLength(500, ErrorMessage = "Yorum en fazla 500 karakter olabilir!")]
        public string? Comment { get; set; }
    }
}
