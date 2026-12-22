namespace AracKiralama.Models
{
    public class RentalLog
    {
        public int Id { get; set; }

        public int RentalId { get; set; }
        public Rental? Rental { get; set; }

        public string Action { get; set; } = "";
        public string? Description { get; set; }
        public string? UserName { get; set; }
        public string? UserRole { get; set; }
        public DateTime Created { get; set; }
    }

    public static class RentalActions
    {
        public const string Olusturuldu = "Rezervasyon oluşturuldu";
        public const string Onaylandi = "Rezervasyon onaylandı";
        public const string TeslimEdildi = "Araç müşteriye teslim edildi";
        public const string IadeAlindi = "Araç iade alındı";
        public const string IptalEdildi = "Rezervasyon iptal edildi";
        public const string Degerlendirildi = "Müşteri değerlendirme yaptı";
    }
}
