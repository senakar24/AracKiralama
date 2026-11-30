using System.ComponentModel.DataAnnotations.Schema;             // [Column] gibi veritabanı etiketleri buradan gelir

namespace AracKiralama.Models                                   // Bu dosya AracKiralama.Models grubuna (klasörüne) ait
{
    // Araç tablosu. Her araç bir markaya ve bir kategoriye bağlıdır (yabancı anahtarlar).
    public class Car : BaseEntity                               // Car tablosu. BaseEntity'den kalıtım: Id, IsActive, Created, Updated burada da var
    {
        public int BrandId { get; set; }                        // Hangi markaya ait? (Brands tablosundaki Id) = yabancı anahtar
        public Brand? Brand { get; set; }                       // O markanın kendisi (car.Brand.Name ile adına ulaşılır) (? = boş bırakılabilir)

        public int CategoryId { get; set; }                     // Hangi kategoride? (Categories tablosundaki Id) = yabancı anahtar
        public Category? Category { get; set; }                 // O kategorinin kendisi (? = boş bırakılabilir)

        public string Model { get; set; } = "";                 // Araç modeli (Clio, Egea...)
        public string Plate { get; set; } = "";                 // Plaka
        public int Year { get; set; }                           // Model yılı
        public string FuelType { get; set; } = "";      // Benzin, Dizel, Elektrik, Hibrit
        public string Transmission { get; set; } = "";  // Manuel, Otomatik
        public int Seats { get; set; } = 5;             // Koltuk sayısı

        [Column(TypeName = "decimal(18,2)")]                    // Veritabanında para tipi olarak sakla (virgülden sonra 2 hane)
        public decimal DailyPrice { get; set; }                 // Günlük kira ücreti

        public string PhotoUrl { get; set; } = "no-car.png";    // Fotoğraf dosyasının adı
        public string? Description { get; set; }                // Açıklama (? = boş bırakılabilir)

        public List<Rental>? Rentals { get; set; }              // Bu kayda bağlı kiralamaların listesi (bire-çok ilişki) (? = boş bırakılabilir)
    }
}
