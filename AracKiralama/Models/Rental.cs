using System.ComponentModel.DataAnnotations.Schema;             // [Column] gibi veritabanı etiketleri buradan gelir

namespace AracKiralama.Models                                   // Bu dosya AracKiralama.Models grubuna (klasörüne) ait
{
    // Kiralama tablosu. Hangi üye, hangi aracı, hangi tarihler arasında,
    // hangi şubeden alıp hangi şubeye bıraktı?
    public class Rental : BaseEntity                            // Rental tablosu. BaseEntity'den kalıtım: Id, IsActive, Created, Updated burada da var
    {
        public int CarId { get; set; }                          // Hangi araç? (Cars tablosundaki Id)
        public Car? Car { get; set; }                           // O aracın kendisi (? = boş bırakılabilir)

        public int UserId { get; set; }                         // Hangi müşteri? (Users tablosundaki Id)
        public User? User { get; set; }                         // O müşterinin kendisi (? = boş bırakılabilir)

        // Aynı tabloya (Location) iki ayrı ilişki: alış yeri ve iade yeri
        public int PickupLocationId { get; set; }               // Aracın alınacağı şubenin Id'si
        public Location? PickupLocation { get; set; }           // Alış şubesinin kendisi (? = boş bırakılabilir)

        public int ReturnLocationId { get; set; }               // Aracın teslim edileceği şubenin Id'si
        public Location? ReturnLocation { get; set; }           // İade şubesinin kendisi (? = boş bırakılabilir)

        public DateTime StartDate { get; set; }                 // Alış tarihi
        public DateTime EndDate { get; set; }                   // İade tarihi

        [Column(TypeName = "decimal(18,2)")]                    // Veritabanında para tipi olarak sakla (virgülden sonra 2 hane)
        public decimal TotalPrice { get; set; }                 // Toplam kira ücreti

        // Beklemede -> Onaylandı -> Tamamlandı   (ya da İptal)
        public string Status { get; set; } = RentalStatus.Beklemede;  // Durum (Beklemede, Onaylandı, Tamamlandı, İptal)
        public string? Note { get; set; }                       // Müşterinin notu (? = boş bırakılabilir)
    }

    // Durum yazılarını tek yerde tutuyoruz, böylece yazım hatası olmaz.
    public static class RentalStatus                            // static: nesne oluşturmadan RentalStatus.Onaylandi diye kullanılır
    {
        public const string Beklemede = "Beklemede";            // const = sabit, hiç değişmez. Yazım hatası yapmamak için
        public const string Onaylandi = "Onaylandı";            // Onaylandı durumu
        public const string Tamamlandi = "Tamamlandı";          // Tamamlandı durumu
        public const string Iptal = "İptal";                    // İptal durumu
    }
}
