namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    // Yönetim paneli ana sayfasındaki kartlar ve listeler
    public class DashboardModel                                 // DashboardModel adında bir sınıf (kalıp) tanımlıyorum
    {
        public int TotalCars { get; set; }                      // Toplam araç sayısı
        public int AvailableCars { get; set; }                  // Müsait araç sayısı
        public int PendingRentals { get; set; }                 // Onay bekleyen kiralama sayısı
        public decimal MonthlyIncome { get; set; }              // Bu ayın geliri

        public List<RentalModel> TodayPickups { get; set; } = new();   // Bugün teslim edilecekler
        public List<RentalModel> TodayReturns { get; set; } = new();   // Bugün iade alınacaklar
    }
}
