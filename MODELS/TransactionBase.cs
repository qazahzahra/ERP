namespace WholesaleRetailERP.Models
{
    public abstract class TransactionBase
    {
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public string PaymentStatus { get; set; } = "Pending";
        public int UserID { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
