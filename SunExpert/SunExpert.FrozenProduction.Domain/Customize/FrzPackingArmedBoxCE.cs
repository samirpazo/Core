using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingArmedBoxCE
    {
        public int PaxID { get; set; }
        public int? TotalBox { get; set; }
        public Decimal? TotalBagWeight { get; set; }
        public int? TotalBags { get; set; }
        public int? PlpID { get; set; }
        public int? TypePacking { get; set; }
        public int? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public string TraceabilityID { get; set; }
        public string TypePackingName { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public List<FrzPackingArmedBoxDetailCE> boxDetails { get; set; }
        public int? PklByp { get; set; }
        public int? VrtID { get; set; }
        public int? isRepacking { get; set; }
        public int? typeArmed { get; set; }
        public int? CumID { get; set; }
        public int? CecID { get; set; }
        public string VrtDescription { get; set; }
        public string TypeCultiveName { get; set; }
        public string CumNombre { get; set; }
        public string TypeCutName { get; set; }
        public string Observation { get; set; }
        public string CecIDs { get; set; }
        public int? PxdID { get; set; }
        public int? TypeVariant { get; set; }
        public int? TypeProduction { get; set; }
        public string TypeVariantName { get; set; }
        public string TypeProductionName { get; set; }
        public string StateFinalName { get; set; }
        public int? PliID { get; set; }
        public int? PipID { get; set; }
        public string CbdBrans { get; set; }
        public int? CbdID { get; set; }
    }
}
