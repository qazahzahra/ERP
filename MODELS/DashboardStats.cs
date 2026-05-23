namespace WholesaleRetailERP.Models
{
    public class DashboardStats
    {
        public int ProductCount { get; set; }
        public int CategoryCount { get; set; }
        public int CustomerCount { get; set; }
        public int VendorCount { get; set; }
        public decimal TotalSalesAmount { get; set; }
        public decimal TotalPurchaseAmount { get; set; }
        public decimal CustomerReceivable { get; set; }
        public decimal VendorPayable { get; set; }
        public int TotalStockUnits { get; set; }
    }
}
