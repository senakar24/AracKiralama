using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class CarModel : BaseModel
    {
        [Display(Name = "Marka")]
        [Required(ErrorMessage = "Marka Seçiniz!")]
        public int BrandId { get; set; }

        [Display(Name = "Marka")]
        public string? BrandName { get; set; }

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori Seçiniz!")]
        public int CategoryId { get; set; }

        [Display(Name = "Kategori")]
        public string? CategoryName { get; set; }

        [Display(Name = "Model")]
        [Required(ErrorMessage = "Model Giriniz!")]
        public string Model { get; set; } = "";

        [Display(Name = "Plaka")]
        [Required(ErrorMessage = "Plaka Giriniz!")]
        public string Plate { get; set; } = "";

        [Display(Name = "Model Yılı")]
        [Range(2000, 2030, ErrorMessage = "Model Yılı 2000-2030 arası olmalıdır!")]
        public int Year { get; set; } = DateTime.Now.Year;

        [Display(Name = "Yakıt Türü")]
        [Required(ErrorMessage = "Yakıt Türü Seçiniz!")]
        public string FuelType { get; set; } = "";

        [Display(Name = "Vites")]
        [Required(ErrorMessage = "Vites Türü Seçiniz!")]
        public string Transmission { get; set; } = "";

        [Display(Name = "Koltuk Sayısı")]
        [Range(2, 9, ErrorMessage = "Koltuk sayısı 2-9 arası olmalıdır!")]
        public int Seats { get; set; } = 5;

        [Display(Name = "Günlük Ücret (₺)")]
        [Required(ErrorMessage = "Günlük Ücret Giriniz!")]
        public decimal DailyPrice { get; set; }

        [Display(Name = "Depozito (₺)")]
        [Range(0, 1000000, ErrorMessage = "Geçerli bir depozito giriniz!")]
        public decimal Deposit { get; set; }

        [Display(Name = "Günlük Km Sınırı")]
        [Range(50, 5000, ErrorMessage = "Km sınırı 50-5000 arası olmalıdır!")]
        public int KmLimit { get; set; } = 300;

        [Display(Name = "Min. Sürücü Yaşı")]
        [Range(18, 40, ErrorMessage = "Yaş sınırı 18-40 arası olmalıdır!")]
        public int MinAge { get; set; } = 21;

        [Display(Name = "Min. Ehliyet Yılı")]
        [Range(0, 15, ErrorMessage = "Ehliyet yılı 0-15 arası olmalıdır!")]
        public int MinLicenseYears { get; set; } = 1;

        [Display(Name = "Km Aşım Ücreti (₺/km)")]
        [Range(0, 100, ErrorMessage = "Km aşım ücreti 0-100 arası olmalıdır!")]
        public decimal ExtraKmPrice { get; set; } = 4;

        [Display(Name = "Güncel Kilometre")]
        [Range(0, 2000000, ErrorMessage = "Kilometre 0 veya daha büyük olmalıdır!")]
        public int CurrentKm { get; set; }

        public double AvgRating { get; set; }
        public int ReviewCount { get; set; }

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        public string? PhotoUrl { get; set; }

        [Display(Name = "Fotoğraf")]
        public IFormFile? PhotoFile { get; set; }

        public bool IsRentedNow { get; set; }
    }
}
