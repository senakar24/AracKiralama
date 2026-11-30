namespace AracKiralama.Models                                   // Bu dosya AracKiralama.Models grubuna (klasörüne) ait
{
    // Bütün tabloların ortak alanları. Diğer sınıflar bundan kalıtım alır.
    public class BaseEntity                                     // BaseEntity adında bir sınıf (kalıp) tanımlıyorum
    {
        public int Id { get; set; }                             // Kayıt numarası (birincil anahtar). Veritabanı otomatik verir
        public bool IsActive { get; set; }                      // Aktif mi? true = evet, false = hayır
        public DateTime Created { get; set; }                   // Kaydın eklendiği tarih
        public DateTime Updated { get; set; }                   // Kaydın son güncellendiği tarih
    }
}
