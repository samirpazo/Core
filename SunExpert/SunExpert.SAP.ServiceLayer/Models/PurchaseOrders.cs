namespace SunExpert.SAP.ServiceLayer.Models
{
    public class PurchaseOrders
    {
        public string? CardCode { get; set; }
        public string? CardName { get; set; }
        public string? DocType { get; set; } // "dDocument_Items" o "dDocument_Service"
        public string? DocObjectCode { get; set; } // "oPurchaseOrders" o "oDrafts"
        public DateTime? DocDate { get; set; }
        public DateTime? DocDueDate { get; set; }
        public DateTime? TaxDate { get; set; }
        public string? DocCurrency { get; set; }
        public double? DocRate { get; set; }
        public int? PaymentGroupCode { get; set; }
        public int? SalesPersonCode { get; set; }
        public string? Comments { get; set; }
        public int? Series { get; set; }
        public int? DocNum { get; set; }
        public double? DiscountPercent { get; set; }


        // UDFs
        public string? U_SYP_BIESRVADQ { get; set; }
        public string? U_SYP_CAMPANA { get; set; }
        public string? U_SYP_OP { get; set; }
        public string? U_SYP_TCOMPRA { get; set; }
        public string? U_SYP_COMENTARIOS { get; set; }
        public string? U_SYP_ANEXO1 { get; set; }
        public string? U_SYP_ANEXO2 { get; set; }
        public string? U_SYP_ANEXO3 { get; set; }
        public string? U_SYP_ANEXO4 { get; set; }
        public int? U_SUN_REQID { get; set; }
        public int? U_SUN_LIQCOMEDOR { get; set; }
        public string? U_SYP_TPO_OP { get; set; }

        public List<PurchaseOrdersDetail>? DocumentLines { get; set; }
    }
}
