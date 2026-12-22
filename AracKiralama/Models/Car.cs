using System.ComponentModel.DataAnnotations.Schema;

namespace AracKiralama.Models
{
    public class Car : BaseEntity
    {
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public string Model { get; set; } = "";
        public string Plate { get; set; } = "";
        public int Year { get; set; }
        public string FuelType { get; set; } = "";
        public string Transmission { get; set; } = "";
        public int Seats { get; set; } = 5;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DailyPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Deposit { get; set; }
        public int KmLimit { get; set; } = 300;
        public int MinAge { get; set; } = 21;
        public int MinLicenseYears { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraKmPrice { get; set; } = 4;
        public int CurrentKm { get; set; }

        public string PhotoUrl { get; set; } = "no-car.png";
        public string? Description { get; set; }

        public List<Rental>? Rentals { get; set; }
        public List<Review>? Reviews { get; set; }
    }
}
