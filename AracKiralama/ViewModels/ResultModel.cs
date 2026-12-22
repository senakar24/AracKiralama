namespace AracKiralama.ViewModels
{
    public class ResultModel
    {
        public bool Status { get; set; }
        public string Message { get; set; } = "";
        public int Days { get; set; }

        public decimal DailyPrice { get; set; }
        public decimal BasePrice { get; set; }
        public decimal ExtrasPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal OneWayFee { get; set; }
        public int KmAllowance { get; set; }
        public decimal Deposit { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
