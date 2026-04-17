namespace SunExpert.SAP.ServiceLayer.Models
{
    public class InventoryGenExits
    {

        public DateTime? TaxDate { get; set; }
        public DateTime? DocDate { get; set; }
        public string? Reference2 { get; set; }
        public string? Comments { get; set; }
        public string? JournalMemo { get; set; }
        public string? U_SYP_RECOGIDO { get; set; }
        public string? U_SYP_AUTORIZADO { get; set; }
        public string? U_SYP_COMENTARIOS { get; set; }
        public string? U_SUN_REQID { get; set; }
        public List<InventoryGenExitLine> DocumentLines { get; set; }
    }

    public class InventoryGenExitLine
    {
        public string? U_SUN_NOMPROY { get; set; }
        public string? U_SYP_REQUERIMIENTO { get; set; }
        public string? U_SUN_REQLINEA { get; set; }
        public string? U_SUN_REQID { get; set; }
        public string? ItemCode { get; set; }
        public string? WarehouseCode { get; set; }
        public double? Quantity { get; set; }
        public string? CostingCode { get; set; }
        public string? CostingCode2 { get; set; }
        public string? CostingCode3 { get; set; }
        public string? ProjectCode { get; set; }
    }
}