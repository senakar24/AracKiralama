using System.ComponentModel.DataAnnotations.Schema;

namespace AracKiralama.Models
{
    public class Rental : BaseEntity
    {
        public string ReservationCode { get; set; } = "";

        public int CarId { get; set; }
        public Car? Car { get; set; }

        public int UserId { get; set; }
        public AppUser? User { get; set; }

        public int PickupLocationId { get; set; }
        public Location? PickupLocation { get; set; }

        public int ReturnLocationId { get; set; }
        public Location? ReturnLocation { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool HasInsurance { get; set; }
        public bool HasExtraDriver { get; set; }
        public bool HasChildSeat { get; set; }
        public bool HasNavigation { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtrasPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OneWayFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = RentalStatus.Beklemede;
        public string? Note { get; set; }

        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedByName { get; set; }

        public DateTime? DeliveredAt { get; set; }
        public string? DeliveredByName { get; set; }
        public int? DeliveryKm { get; set; }
        public int? DeliveryFuel { get; set; }
        public string? DeliveryChecklist { get; set; }
        public string? DeliveryNote { get; set; }

        public DateTime? ReturnedAt { get; set; }
        public string? ReturnedByName { get; set; }
        public int? ReturnKm { get; set; }
        public int? ReturnFuel { get; set; }
        public string? ReturnNote { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraKmFee { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal FuelFee { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal LateFee { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal DamageFee { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal CleaningFee { get; set; }

        public DateTime? CancelledAt { get; set; }
        public string? CancelledByName { get; set; }
        public string? CancelReason { get; set; }

        public List<RentalLog>? Logs { get; set; }
        public Review? Review { get; set; }

        [NotMapped]
        public decimal ExtraCharges => ExtraKmFee + FuelFee + LateFee + DamageFee + CleaningFee;
        [NotMapped]
        public decimal GrandTotal => TotalPrice + ExtraCharges;
    }

    public static class RentalStatus
    {
        public const string Beklemede = "Beklemede";
        public const string Onaylandi = "Onaylandı";
        public const string Kirada = "Kirada";
        public const string Tamamlandi = "Tamamlandı";
        public const string Iptal = "İptal";
    }

    public static class RentalExtras
    {
        public const decimal InsurancePrice = 250;
        public const decimal ExtraDriverPrice = 100;
        public const decimal ChildSeatPrice = 120;
        public const decimal NavigationPrice = 150;

        public const decimal OneWayFee = 750;

        public const int DiscountDays = 7;
        public const decimal DiscountRate = 0.10m;
    }

    public static class RentalFees
    {
        public const decimal FuelPerEighth = 300;
        public const decimal FuelServiceFee = 250;
        public const decimal InsuranceDeductible = 2500;
        public const decimal CleaningFee = 750;

        public static readonly string[] Checklist =
        {
            "Ruhsat ve sigorta poliçesi", "Stepne", "Kriko ve bijon anahtarı", "İlk yardım çantası",
            "Yangın söndürme tüpü", "Reflektör (üçgen)", "HGS etiketi", "Yedek anahtar"
        };

        public static string FuelText(int? level)
        {
            if (level == null) return "-";
            if (level == 8) return "8/8 (Dolu)";
            if (level == 0) return "0/8 (Boş)";
            return level + "/8";
        }
    }
}
