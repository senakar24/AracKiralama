namespace AracKiralama.ViewModels
{
    public class DashboardModel
    {
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int PendingRentals { get; set; }
        public decimal MonthlyIncome { get; set; }
        public int RentedCars { get; set; }
        public int LateReturns { get; set; }

        public List<RentalModel> TodayPickups { get; set; } = new();
        public List<RentalModel> TodayReturns { get; set; } = new();
    }
}
