namespace Ketiga.ResponseModel
{
    public class ListInvoiceResponse
    {
        public string InvoiceId { get; set; } = string.Empty;
        public decimal SystemTotal { get; set; }
        public decimal CalculatedTotal { get; set; }
        public bool IsMatch { get; set; }
    }
}
