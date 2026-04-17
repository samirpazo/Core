using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingOrderFabricationDataCE
    {
        public int? AbsoluteEntry { get; set; }
        public int? DocumentNumber { get; set; }
        public int? Series { get; set; }
        public string ItemNo { get; set; }
        public string ProductionOrderStatus { get; set; }
        public string ProductionOrderType { get; set; }
        public double PlannedQuantity { get; set; }
        public double CompletedQuantity { get; set; }
        public double RejectedQuantity { get; set; }
        public DateTime PostingDate { get; set; }
        public DateTime DueDate { get; set; }
        public int? ProductionOrderOriginEntry { get; set; }
        public int? ProductionOrderOriginNumber { get; set; }
        public string ProductionOrderOrigin { get; set; }
        public int? UserSignature { get; set; }
        public string Remarks { get; set; }
        public DateTime? ClosingDate { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string CustomerCode { get; set; }
        public string Warehouse { get; set; }
        public string InventoryUOM { get; set; }
        public string JournalRemarks { get; set; }
        public DateTime CreationDate { get; set; }
        public string Printed { get; set; }
        public string DistributionRule { get; set; }
        public string Project { get; set; }
        public string DistributionRule2 { get; set; }
        public string DistributionRule3 { get; set; }
        public string DistributionRule4 { get; set; }
        public string DistributionRule5 { get; set; }
        public int? UoMEntry { get; set; }
        public DateTime StartDate { get; set; }
        public string ProductDescription { get; set; }
        public int? Priority { get; set; }
        public string RoutingDateCalculation { get; set; }
        public string UpdateAllocation { get; set; }
        public string SAPPassport { get; set; }
        public string AttachmentEntry { get; set; }
        public string PickRemarks { get; set; }
        public string U_SYP_TURNO { get; set; }
        public int? U_SYP_NROPALLETS { get; set; }
        public string U_SYP_PRESENTACION { get; set; }
        public string U_SYP_TIPOPROCESO { get; set; }
        public string U_SYP_OPMA { get; set; }
        public string U_SYP_NUMOBMA { get; set; }
        public int? U_SYP_NPPOFB { get; set; }
        public string U_SYP_NPTOFB { get; set; }
        public string U_SYP_ESTADO { get; set; }
        public string U_SYP_CPROD { get; set; }
        public string U_SYP_CONGELADO { get; set; }
        public string U_SYP_HRSCONGE { get; set; }

        public List<ProductionOrderLine> ProductionOrderLines { get; set; }
    }

    public class ProductionOrderLine
    {
        public int? DocumentAbsoluteEntry { get; set; }
        public int? LineNumber { get; set; }
        public string ItemNo { get; set; }
        public double BaseQuantity { get; set; }
        public double PlannedQuantity { get; set; }
        public double IssuedQuantity { get; set; }
        public string ProductionOrderIssueType { get; set; }
        public string Warehouse { get; set; }
        public int? VisualOrder { get; set; }
        public string DistributionRule { get; set; }
        public string LocationCode { get; set; }
        public string Project { get; set; }
        public string DistributionRule2 { get; set; }
        public string DistributionRule3 { get; set; }
        public string DistributionRule4 { get; set; }
        public string DistributionRule5 { get; set; }
        public int? UoMEntry { get; set; }
        public int? UoMCode { get; set; }
        public string WipAccount { get; set; }
        public string ItemType { get; set; }
        public string LineText { get; set; }
        public double AdditionalQuantity { get; set; }
        public string ResourceAllocation { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string StageID { get; set; }
        public double RequiredDays { get; set; }
        public string ItemName { get; set; }
        public string WeightOfRecycledPlastic { get; set; }
        public string PlasticPackageExemptionReason { get; set; }
        public string U_SYP_CONCEP { get; set; }
        public List<string> SerialNumbers { get; set; }
        public List<string> BatchNumbers { get; set; }
    }

}
