using System;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingArmedPalletDetailCE
    {
        public int PadID { get; set; }
        public int? PapID { get; set; }
        public int? PaxID { get; set; }
        public int? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public string TraceabilityID { get; set; }
        public int? TypePacking { get; set; }
        public int? TotalBox { get; set; }
        public decimal? TotalBagWeight { get; set; }
        public FrzPackingArmedPallet armedPallet { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public decimal? WeightBox { get; set; }
        public string DueDateString { get; set; }
        public int? VrtID { get; set; }
        public DateTime? DueDate { get; set; }
        public int? CidID { get; set; }
        public int? TypeCut { get; set; }
        public int? PklByp { get; set; }
        public int? typeArmed { get; set; }
        public int? isRepacking { get; set; }
        public int? CecID { get; set; }
        public string Observation { get; set; }
        public string CecDescription { get; set; }
        public int? PxdID { get; set; }
        public int? TypeVariant { get; set; }
        public int? TypeProduction { get; set; }
        public string TypeVariantName { get; set; }
        public string TypeProductionName { get; set; }
        public string StateFinalName { get; set; }
        public string PxdIDs { get; set; }
        public string TotalBoxs { get; set; }
        public string TotalBagWeights { get; set; }
        public int? StateFinal { get; set; }
        public int? PipID { get; set; }
        public int? TypeObservation { get; set; }
        public int? TypeGroup { get; set; }
        public int? TypeSubGroup { get; set; }
    }
}
