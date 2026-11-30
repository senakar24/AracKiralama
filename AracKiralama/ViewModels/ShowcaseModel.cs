using Microsoft.AspNetCore.Mvc.Rendering;                       // Açılır liste elemanı (SelectListItem) buradan gelir

namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    // Vitrin (ana sayfa): Araç listesi + filtre seçenekleri + seçili filtreler
    public class ShowcaseModel                                  // ShowcaseModel adında bir sınıf (kalıp) tanımlıyorum
    {
        public List<CarModel> Cars { get; set; } = new();       // Bu kayda bağlı araçların listesi (bire-çok ilişki)

        // Açılır listeler
        public List<SelectListItem> Brands { get; set; } = new();  // Marka filtresinin seçenekleri
        public List<SelectListItem> Categories { get; set; } = new();  // Kategori filtresinin seçenekleri

        // Kullanıcının seçtiği filtreler (formdan GET ile gelir)
        public int? BrandId { get; set; }                       // Hangi markaya ait? (Brands tablosundaki Id) = yabancı anahtar (? = boş bırakılabilir)
        public int? CategoryId { get; set; }                    // Hangi kategoride? (Categories tablosundaki Id) = yabancı anahtar (? = boş bırakılabilir)
        public string? FuelType { get; set; }                   // Yakıt türü (Benzin, Dizel...) (? = boş bırakılabilir)
        public string? Transmission { get; set; }               // Vites türü (Manuel, Otomatik) (? = boş bırakılabilir)
        public string? Sort { get; set; }                       // Sıralama: artan ya da azalan

        public List<LocationModel> Locations { get; set; } = new();  // Şubeler bölümündeki şubeler

        // Giriş yapmış üyenin kendi kiralamaları (üye değilse boş kalır)
        public List<RentalModel> MyRentals { get; set; } = new();  // Giriş yapan müşterinin kiralamaları
    }
}
