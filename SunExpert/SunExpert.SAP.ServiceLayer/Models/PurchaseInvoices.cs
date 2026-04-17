namespace SunExpert.SAP.ServiceLayer.Models
{
    public class PurchaseInvoices
    {
        public string? CardCode { get; set; }
        public DateTime? DocDate { get; set; }
        public DateTime? DocDueDate { get; set; }
        public DateTime? TaxDate { get; set; }
        public string? Comments { get; set; }
        public string? DocType { get; set; } // I: Articulo, S: Servicio
        public string? U_SYP_BIESRVADQ { get; set; }

        public List<PurchaseInvoiceLine>? DocumentLines { get; set; }
    }

    public class PurchaseInvoiceLine
    {
        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public double? Quantity { get; set; }
        public double? UnitPrice { get; set; }
        public string? WarehouseCode { get; set; } //Articulo
        public string? TaxCode { get; set; }
        public string? AccountCode { get; set; } //Servicio
        public string? LineType { get; set; } //Servicio
        public string? U_TipoLinea { get; set; } //Servicio
    }
}
