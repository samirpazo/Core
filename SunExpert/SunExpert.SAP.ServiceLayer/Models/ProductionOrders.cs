namespace SunExpert.SAP.ServiceLayer.Models
{
    public class ProductionOrders
    {
        public string? ItemNo { get; set; }               // Código del producto principal a producir
        public double? PlannedQuantity { get; set; }        // Cantidad planeada a producir
        public string? PostingDate { get; set; }            // Fecha de contabilización (yyyy-MM-dd)
        public string? ProductionOrderStatus { get; set; }            // Fecha de contabilización (yyyy-MM-dd)
        public string? DueDate { get; set; }                // Fecha de vencimiento (yyyy-MM-dd)
        public string? U_SYP_NUMOBMA { get; set; }          // Campo de usuario personalizado
        public string? DistributionRule { get; set; }
        public string? DistributionRule2 { get; set; }
        public string? DistributionRule3 { get; set; }
        public string? Project { get; set; }                // Código del proyecto (si aplica)
        public string? U_SUN_PLTID { get; set; }

        public List<ProductionOrderLine>? ProductionOrderLines { get; set; }  // Lista de líneas de componentes
    }

    public class ProductionOrderLine
    {
        public string? ItemNo { get; set; }               // Componente (materia prima)
        public double? PlannedQuantity { get; set; }        // Cantidad de ese componente a usar
        public string? ProductionOrderIssueType { get; set; } = "im_Manual"; // Tipo de emisión
        public string? DistributionRule { get; set; }
        public string? DistributionRule2 { get; set; }
        public string? DistributionRule3 { get; set; }
        public string? Project { get; set; }
    }

}
