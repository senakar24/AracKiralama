using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class RentalModel : BaseModel
    {
        [Display(Name = "Araç")]
        [Required(ErrorMessage = "Araç Seçiniz!")]
        public int CarId { get; set; }

        [Display(Name = "Araç")]
        public string? CarName { get; set; }

        [Display(Name = "Plaka")]
        public string? Plate { get; set; }

        [Display(Name = "Müşteri")]
        public int UserId { get; set; }

        [Display(Name = "Müşteri")]
        public string? UserFullName { get; set; }

        [Display(Name = "Alış Yeri")]
        [Range(1, int.MaxValue, ErrorMessage = "Alış Yeri Seçiniz!")]
        public int PickupLocationId { get; set; }

        [Display(Name = "Alış Yeri")]
        public string? PickupLocationName { get; set; }

        [Display(Name = "İade Yeri")]
        [Range(1, int.MaxValue, ErrorMessage = "İade Yeri Seçiniz!")]
        public int ReturnLocationId { get; set; }

        [Display(Name = "İade Yeri")]
        public string? ReturnLocationName { get; set; }

        [Display(Name = "Alış Tarihi")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Display(Name = "İade Tarihi")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);

        [Display(Name = "Rezervasyon No")]
        public string? ReservationCode { get; set; }

        [Display(Name = "Mini Hasar Sigortası")]
        public bool HasInsurance { get; set; }

        [Display(Name = "Ek Sürücü")]
        public bool HasExtraDriver { get; set; }

        [Display(Name = "Bebek Koltuğu")]
        public bool HasChildSeat { get; set; }

        [Display(Name = "Navigasyon")]
        public bool HasNavigation { get; set; }

        [Display(Name = "Ek Hizmetler (₺)")]
        public decimal ExtrasPrice { get; set; }

        [Display(Name = "İndirim (₺)")]
        public decimal DiscountAmount { get; set; }

        [Display(Name = "Tek Yön Ücreti (₺)")]
        public decimal OneWayFee { get; set; }

        public DateTime? DeliveredAt { get; set; }
        public string? DeliveredByName { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public string? ReturnedByName { get; set; }
        public decimal ExtraCharges { get; set; }
        public bool HasReview { get; set; }
        public List<AracKiralama.Models.RentalLog>? Logs { get; set; }

        [Display(Name = "Toplam Ücret (₺)")]
        public decimal TotalPrice { get; set; }

        [Display(Name = "Durum")]
        public string? Status { get; set; }

        [Display(Name = "Not")]
        public string? Note { get; set; }
    }
}
