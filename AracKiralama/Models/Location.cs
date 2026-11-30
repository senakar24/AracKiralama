namespace AracKiralama.Models                                   // Bu dosya AracKiralama.Models grubuna (klasörüne) ait
{
    // Şube / teslim noktası (Havalimanı, Şehir Merkezi ...).
    // Kiralamada aracın alınacağı ve iade edileceği yer olarak kullanılır.
    public class Location : BaseEntity                          // Location tablosu. BaseEntity'den kalıtım: Id, IsActive, Created, Updated burada da var
    {
        public string Name { get; set; } = "";                  // Ad
        public string City { get; set; } = "";                  // Şehir
        public string Address { get; set; } = "";               // Adres
        public string Phone { get; set; } = "";                 // Telefon numarası
    }
}
