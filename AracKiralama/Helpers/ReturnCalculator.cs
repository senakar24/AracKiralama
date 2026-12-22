using AracKiralama.Models;

namespace AracKiralama.Helpers
{
    public static class ReturnCalculator
    {
        public static ReturnResult Calculate(Rental rental, Car car, DateTime returnedAt, int returnKm, int returnFuel,
                                             decimal damageFee, bool cleaning)
        {
            var r = new ReturnResult();
            int days = (rental.EndDate.Date - rental.StartDate.Date).Days;
            if (days < 1) days = 1;

            r.AllowedKm = car.KmLimit * days;
            r.DrivenKm = Math.Max(0, returnKm - (rental.DeliveryKm ?? returnKm));
            r.ExtraKm = Math.Max(0, r.DrivenKm - r.AllowedKm);
            r.ExtraKmFee = r.ExtraKm * car.ExtraKmPrice;

            r.MissingFuel = Math.Max(0, (rental.DeliveryFuel ?? 8) - returnFuel);
            if (r.MissingFuel > 0)
                r.FuelFee = r.MissingFuel * RentalFees.FuelPerEighth + RentalFees.FuelServiceFee;

            r.LateDays = Math.Max(0, (returnedAt.Date - rental.EndDate.Date).Days);
            r.LateFee = r.LateDays * car.DailyPrice;

            r.DamageFee = Math.Max(0, damageFee);
            if (rental.HasInsurance && r.DamageFee > RentalFees.InsuranceDeductible)
            {
                r.InsuranceCovered = r.DamageFee - RentalFees.InsuranceDeductible;
                r.DamageFee = RentalFees.InsuranceDeductible;
            }

            r.CleaningFee = cleaning ? RentalFees.CleaningFee : 0;

            r.Total = r.ExtraKmFee + r.FuelFee + r.LateFee + r.DamageFee + r.CleaningFee;

            r.Deposit = car.Deposit;
            r.DepositRefund = Math.Max(0, r.Deposit - r.Total);
            r.CollectFromCustomer = Math.Max(0, r.Total - r.Deposit);
            return r;
        }
    }

    public class ReturnResult
    {
        public int AllowedKm { get; set; }
        public int DrivenKm { get; set; }
        public int ExtraKm { get; set; }
        public decimal ExtraKmFee { get; set; }
        public int MissingFuel { get; set; }
        public decimal FuelFee { get; set; }
        public int LateDays { get; set; }
        public decimal LateFee { get; set; }
        public decimal DamageFee { get; set; }
        public decimal InsuranceCovered { get; set; }
        public decimal CleaningFee { get; set; }
        public decimal Total { get; set; }
        public decimal Deposit { get; set; }
        public decimal DepositRefund { get; set; }
        public decimal CollectFromCustomer { get; set; }
    }
}
