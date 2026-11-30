using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    // ViewModel: Sayfada gösterdiğimiz/formdan aldığımız veri.
    // Entity'yi doğrudan sayfaya vermek yerine bunu kullanırız.
    public class BaseModel                                      // BaseModel adında bir sınıf (kalıp) tanımlıyorum
    {
        public int Id { get; set; }                             // Kayıt numarası (birincil anahtar). Veritabanı otomatik verir

        [Display(Name = "Aktif")]                               // Formda bu alanın etiketi "Aktif" yazar
        public bool IsActive { get; set; }                      // Aktif mi? true = evet, false = hayır
        public DateTime Created { get; set; }                   // Kaydın eklendiği tarih
        public DateTime Updated { get; set; }                   // Kaydın son güncellendiği tarih
    }
}
