using System.ComponentModel.DataAnnotations;                    // [Required], [Display] gibi doğrulama etiketleri buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    public class RentalModel : BaseModel                        // RentalModel: sayfada gösterilen/formdan gelen veri. Id, IsActive, Created, Updated BaseModel'den gelir
    {
        [Display(Name = "Araç")]                                // Formda bu alanın etiketi "Araç" yazar
        [Required(ErrorMessage = "Araç Seçiniz!")]              // Zorunlu alan. Boş bırakılırsa "Araç Seçiniz!" hatası çıkar
        public int CarId { get; set; }                          // Hangi araç? (Cars tablosundaki Id)

        [Display(Name = "Araç")]                                // Formda bu alanın etiketi "Araç" yazar
        public string? CarName { get; set; }                    // Araç adı (Marka + Model), Controller'da doldurulur (? = boş bırakılabilir)

        [Display(Name = "Plaka")]                               // Formda bu alanın etiketi "Plaka" yazar
        public string? Plate { get; set; }                      // Plaka (? = boş bırakılabilir)

        [Display(Name = "Müşteri")]                             // Formda bu alanın etiketi "Müşteri" yazar
        public int UserId { get; set; }                         // Hangi müşteri? (Users tablosundaki Id)

        [Display(Name = "Müşteri")]                             // Formda bu alanın etiketi "Müşteri" yazar
        public string? UserFullName { get; set; }               // Müşteri adı. AutoMapper Rental.User.FullName'den otomatik doldurur (? = boş bırakılabilir)

        [Display(Name = "Alış Yeri")]                           // Formda bu alanın etiketi "Alış Yeri" yazar
        [Range(1, int.MaxValue, ErrorMessage = "Alış Yeri Seçiniz!")]  // Değer bu aralıkta olmalı (0 = seçilmedi demek, kabul edilmez)
        public int PickupLocationId { get; set; }               // Aracın alınacağı şubenin Id'si

        [Display(Name = "Alış Yeri")]                           // Formda bu alanın etiketi "Alış Yeri" yazar
        public string? PickupLocationName { get; set; }         // Alış şubesi adı. AutoMapper otomatik doldurur (? = boş bırakılabilir)

        [Display(Name = "İade Yeri")]                           // Formda bu alanın etiketi "İade Yeri" yazar
        [Range(1, int.MaxValue, ErrorMessage = "İade Yeri Seçiniz!")]  // Değer bu aralıkta olmalı (0 = seçilmedi demek, kabul edilmez)
        public int ReturnLocationId { get; set; }               // Aracın teslim edileceği şubenin Id'si

        [Display(Name = "İade Yeri")]                           // Formda bu alanın etiketi "İade Yeri" yazar
        public string? ReturnLocationName { get; set; }         // İade şubesi adı. AutoMapper otomatik doldurur (? = boş bırakılabilir)

        [Display(Name = "Alış Tarihi")]                         // Formda bu alanın etiketi "Alış Tarihi" yazar
        [DataType(DataType.Date)]                               // Kutu tarih seçici olarak görünsün
        public DateTime StartDate { get; set; } = DateTime.Today;  // Alış tarihi

        [Display(Name = "İade Tarihi")]                         // Formda bu alanın etiketi "İade Tarihi" yazar
        [DataType(DataType.Date)]                               // Kutu tarih seçici olarak görünsün
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);  // İade tarihi

        [Display(Name = "Toplam Ücret (₺)")]                    // Formda bu alanın etiketi "Toplam Ücret (₺)" yazar
        public decimal TotalPrice { get; set; }                 // Toplam kira ücreti

        [Display(Name = "Durum")]                               // Formda bu alanın etiketi "Durum" yazar
        public string? Status { get; set; }                     // Durum (Beklemede, Onaylandı, Tamamlandı, İptal) (? = boş bırakılabilir)

        [Display(Name = "Not")]                                 // Formda bu alanın etiketi "Not" yazar
        public string? Note { get; set; }                       // Müşterinin notu (? = boş bırakılabilir)
    }
}
