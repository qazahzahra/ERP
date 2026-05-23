namespace WholesaleRetailERP.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public string Unit { get; set; } = "PCS";
        public string ProductDescription { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
}
