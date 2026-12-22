using AracKiralama.Models;

namespace AracKiralama.Helpers
{
    public static class PriceCalculator
    {
        public static PriceResult Calculate(decimal dailyPrice, int days, bool insurance, bool extraDriver, bool childSeat, bool navigation,
                                            bool oneWay = false)
        {
            var result = new PriceResult();
            result.Days = days;
            result.BasePrice = dailyPrice * days;

            decimal extrasPerDay = 0;
            if (insurance) extrasPerDay += RentalExtras.InsurancePrice;
            if (extraDriver) extrasPerDay += RentalExtras.ExtraDriverPrice;
            if (childSeat) extrasPerDay += RentalExtras.ChildSeatPrice;
            if (navigation) extrasPerDay += RentalExtras.NavigationPrice;
            result.ExtrasPrice = extrasPerDay * days;

            if (days >= RentalExtras.DiscountDays)
                result.Discount = Math.Round(result.BasePrice * RentalExtras.DiscountRate, 2);

            if (oneWay) result.OneWayFee = RentalExtras.OneWayFee;

            result.TotalPrice = result.BasePrice + result.ExtrasPrice + result.OneWayFee - result.Discount;
            return result;
        }
    }

    public class PriceResult
    {
        public int Days { get; set; }
        public decimal BasePrice { get; set; }
        public decimal ExtrasPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal OneWayFee { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
