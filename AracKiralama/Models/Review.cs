namespace AracKiralama.Models
{
    public class Review : BaseEntity
    {
        public int RentalId { get; set; }
        public Rental? Rental { get; set; }

        public int CarId { get; set; }
        public Car? Car { get; set; }

        public int UserId { get; set; }
        public AppUser? User { get; set; }

        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
