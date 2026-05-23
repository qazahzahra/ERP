namespace WholesaleRetailERP.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int PartyID { get; set; }
        public int ReferenceID { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string PartyName { get; set; } = string.Empty;
        public string ReferenceNo { get; set; } = string.Empty;
    }
}
