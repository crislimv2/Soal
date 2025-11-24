namespace Ketiga.Models
{
    public class InvoiceDetail
    {
        public int InvoiceDetailId { get; set; }
        public string InvoiceId { get; set; } = string.Empty;
        public int Qty { get; set; }
        public decimal Price { get; set; }
    }
}
