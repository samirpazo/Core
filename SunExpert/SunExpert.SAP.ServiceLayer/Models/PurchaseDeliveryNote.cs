namespace SunExpert.SAP.ServiceLayer.Models
{
    public class PurchaseDeliveryNote
    {
        public DateTime? DocDate { get; set; }
        public string? CardCode { get; set; }
        public string? CardName { get; set; }
        public string? Comments { get; set; }
        public string? JournalMemo { get; set; }
        public string? DocCurrency { get; set; }
        public string? NumAtCard { get; set; }

        public int? U_SUN_REQID { get; set; }
        public string? U_SYP_MDTO { get; set; }
        public string? U_SYP_MDSO { get; set; }
        public string? U_SYP_MDCO { get; set; }
        public int? U_SYP_NROJABAS { get; set; }
        public double? U_SYP_PESORECEP { get; set; }
        public string? U_SYP_PROCEDENCIA { get; set; }
        public string? U_SYP_FUNDO { get; set; }
        public string? U_SYP_LOCALIDAD { get; set; }
        public string? U_SUN_LOTERECEPCIONID { get; set; }
        public string? U_SUN_ORIGENSUNEXPERT { get; set; }

        public List<DocumentLine>? DocumentLines { get; set; }
    }

    public class DocumentLine
    {
        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public double? Quantity { get; set; }
        public double? UnitPrice { get; set; }
        public string? TaxCode { get; set; }
        public string? WarehouseCode { get; set; }
        public string? Currency { get; set; }
        public int? U_SYP_NRO_JABAS { get; set; }
        public string? U_SYP_CALIDAD { get; set; }
        public string? U_SYP_CCALIBRE { get; set; }
        public string? U_SYP_REQCOMENTARIO { get; set; }

        public List<BatchNumberss>? BatchNumbers { get; set; }
    }

    public class BatchNumberss
    {
        public string? BatchNumber { get; set; }
        public double? Quantity { get; set; }
    }
}