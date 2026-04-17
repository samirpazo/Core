namespace SunExpert.SAP.ServiceLayer.Models
{
    public class InventoryGenExits2
    {
        public List<ProductionDocumentLine>? DocumentLines { get; set; }
        public DateTime? DocDate { get; set; }
    }

    public class ProductionDocumentLine
    {
        public int? BaseLine { get; set; }
        public int? BaseEntry { get; set; }
        public int? BaseType { get; set; }
        public double? Quantity { get; set; }
        public string? WarehouseCode { get; set; }
        public string? CostingCode { get; set; }
        public string? CostingCode2 { get; set; }
        public string? CostingCode3 { get; set; }
        public string? ProjectCode { get; set; }
    }

}