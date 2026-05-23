namespace WholesaleRetailERP.Models
{
    public class Purchase : TransactionBase
    {
        public int PurchaseID { get; set; }
        public string PurchaseInvoiceNo { get; set; } = string.Empty;
        public int VendorID { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public List<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
    }

    public class PurchaseItem : TransactionItemBase
    {
        public int PurchaseItemID { get; set; }
        public int PurchaseID { get; set; }
    }
}
