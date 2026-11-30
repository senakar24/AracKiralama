namespace AracKiralama.Models                                   // Bu dosya AracKiralama.Models grubuna (klasörüne) ait
{
    // Marka tablosu (Renault, Fiat ...). Bir markanın birden çok aracı olur (1-N).
    public class Brand : BaseEntity                             // Brand tablosu. BaseEntity'den kalıtım: Id, IsActive, Created, Updated burada da var
    {
        public string Name { get; set; } = "";                  // Ad

        public List<Car>? Cars { get; set; }                    // Bu kayda bağlı araçların listesi (bire-çok ilişki) (? = boş bırakılabilir)
    }
}
