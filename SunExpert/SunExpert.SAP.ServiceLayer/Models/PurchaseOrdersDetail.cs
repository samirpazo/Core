namespace SunExpert.SAP.ServiceLayer.Models
{
    public class PurchaseOrdersDetail
    {
        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public double? Quantity { get; set; }
        public double? UnitPrice { get; set; }
        public double? Price { get; set; }
        public string? TaxCode { get; set; }
        public double? TaxPercentagePerRow { get; set; }
        public double? TaxTotal { get; set; }
        public string? Currency { get; set; }
        public double? Rate { get; set; }
        public string? AccountCode { get; set; }
        public DateTime? ShipDate { get; set; }
        public string? MeasureUnit { get; set; }
        public string? CostingCode { get; set; }
        public string? CostingCode2 { get; set; }
        public string? CostingCode3 { get; set; }
        public string? ProjectCode { get; set; }
        public double? DiscountPercent { get; set; }

        // UDFs en líneas
        public string? U_SYP_NOMCC { get; set; }
        public string? U_SYP_NOMLN { get; set; }
        public string? U_SYP_NOMTIPO { get; set; }
        public string? U_SUN_NOMPROY { get; set; }
        public DateTime? U_SYP_FECHAR { get; set; }
        public string? U_SYP_REQCOMENTARIO { get; set; }
        public string? U_SUN_REQLINEA { get; set; }
        public int? U_SYP_CANTSER { get; set; }
        public int? U_SUN_REQID { get; set; }
        public string? U_SYP_UNMED { get; set; }
        public string? U_SYP_TIPOCTA { get; set; }
    }
}
