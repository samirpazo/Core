namespace SunExpert.SAP.ServiceLayer.Models
{
    public class PurchaseDeliveryNote2
    {
        public DateTime? DocDate { get; set; }
        public List<DocumentLinee>? DocumentLines { get; set; }
    }

    public class DocumentLinee
    {
        public int? BaseType { get; set; }
        public double? Quantity { get; set; }
        public int? BaseEntry { get; set; }
        public string? CostingCode { get; set; }
        public string? CostingCode2 { get; set; }
        public string? CostingCode3 { get; set; }
        public string? ProjectCode { get; set; }

        public List<BatchNumbersss>? BatchNumbers { get; set; }
    }

    public class BatchNumbersss
    {
        public string? BatchNumber { get; set; }
        public double? Quantity { get; set; }
    }
}
