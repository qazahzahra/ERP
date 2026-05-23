namespace WholesaleRetailERP.Models
{
    public class Sale : TransactionBase
    {
        public int SaleID { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public List<SaleItem> Items { get; set; } = new List<SaleItem>();
    }

    public class SaleItem : TransactionItemBase
    {
        public int SaleItemID { get; set; }
        public int SaleID { get; set; }
    }
}
