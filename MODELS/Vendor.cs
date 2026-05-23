namespace WholesaleRetailERP.Models
{
    public class Vendor : ContactBase
    {
        public int VendorID { get; set; }
        public decimal TotalPurchases { get; set; }
        public decimal TotalPayments { get; set; }
        public decimal Balance { get; set; }
    }
}
