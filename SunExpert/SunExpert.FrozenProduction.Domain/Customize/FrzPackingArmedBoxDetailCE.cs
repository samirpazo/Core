using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingArmedBoxDetailCE
    {
        public int? PxdID { get; set; }
        public int? PaxID { get; set; }
        public int? PssID { get; set; }
        public int? bagutilizadas { get; set; }
        public string TraceabilityID { get; set; }
        public FrzPackingArmedBox armedBox { get; set; }
        public decimal? BagWeight { get; set; }
        public int? BoxBag { get; set; }
        public int? TypePacking { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public int? PklByp { get; set; }
        public int? typeArmed { get; set; }
        public int? VrtID { get; set; }
        public int? TypeCut { get; set; }
        public int? CecID { get; set; }
        public string RcfIDs { get; set; }
        public string Observation { get; set; }
        public int? TypeVariant { get; set; }
        public int? TypeProduction { get; set; }
        public string TypeVariantName { get; set; }
        public string TypeProductionName { get; set; }
        public int? StateFinal { get; set; }
        public string TypeCutName { get; set; }
        public string TypePackingName { get; set; }
        public string StateFinalName { get; set; }
        public string TypeCultiveName { get; set; }
        public string typeLineName { get; set; }
        public int? PipID { get; set; }
        public string CbdBrans { get; set; }
        public int? TypeObservation { get; set; }
        public int? TypeGroup { get; set; }
        public int? TypeSubGroup { get; set; }
    }
}
