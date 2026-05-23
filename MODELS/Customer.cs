namespace WholesaleRetailERP.Models
{
    public class Customer : ContactBase
    {
        public int CustomerID { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalPayments { get; set; }
        public decimal Balance { get; set; }
    }
}
