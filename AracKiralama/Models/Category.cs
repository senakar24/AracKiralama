namespace AracKiralama.Models                                   // Bu dosya AracKiralama.Models grubuna (klasörüne) ait
{
    // Araç sınıfı (Ekonomik, Orta, SUV, Lüks). Bir kategoride birden çok araç olur (1-N).
    public class Category : BaseEntity                          // Category tablosu. BaseEntity'den kalıtım: Id, IsActive, Created, Updated burada da var
    {
        public string Name { get; set; } = "";                  // Ad
        public string? Description { get; set; }                // Açıklama (? = boş bırakılabilir)

        public List<Car>? Cars { get; set; }                    // Bu kayda bağlı araçların listesi (bire-çok ilişki) (? = boş bırakılabilir)
    }
}
