namespace SunExpert.SAP.ServiceLayer.Models
{
    public class CreateOrdersDetail
    {
        public int LineNum { get; set; }
        public string? ItemCode { get; set; }
        public double? Quantity { get; set; }
        public double? UnitPrice { get; set; }
        public double? DiscountPercent { get; set; }

        public string? WarehouseCode { get; set; }
        public string? TaxCode { get; set; }

        public string? FreeText { get; set; }
        public Dictionary<string, object>? UserFields { get; set; }
    }
}
