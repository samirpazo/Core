using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingLineInPeriodsCE
    {
        public int PipID { get; set; }
        public int? CecID { get; set; }
        public int? CumID { get; set; }
        public int? TypeCut { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreate { get; set; }
        public int? UsrUpdate { get; set; }
        public int? SecStatus { get; set; }
        public int? PipStatus { get; set; }
        public int? TypePeriod { get; set; }
        public int? PliID { get; set; }
        public string TypePeriodName { get; set; }
        public string TypeCutName { get; set; }
        public string CumNombre { get; set; }
        public string CecDescription { get; set; }
        public string HourBegin { get; set; }
        public string HourEnd { get; set; }
        public int? PklID { get; set; }
        public int? TypePacking { get; set; }
        public string TypePackingName { get; set; }
        public decimal? WeightPacking { get; set; }
        public int? QuantityBag { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string StateFinalName { get; set; }
        public string TypeProductionName { get; set; }
        public string TypeVariantName { get; set; }
        public string TcpDescription { get; set; }
        public int? StateFinal { get; set; }
        public int? TypeProduction { get; set; }
        public int? TypeVariant { get; set; }
        public decimal? FruitProcessed { get; set; }
        public int? PchID { get; set; }
        public string TraceabilityID { get; set; }
        public string VrtDescription { get; set; }
        public int? VrtID { get; set; }
        public int? TcpID { get; set; }
        public string CbdBrans { get; set; }
        public int? CbdID { get; set; }
        public decimal? FruitProcessedSend { get; set; }
        public decimal? FruitAvailable { get; set; }
        public int? CountPeriodActive { get; set; }
    }
}
