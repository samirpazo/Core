using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingSealedBagsCE
    {
        public int PssID { get; set; }
        public int? countsealedbags { get; set; }
        public int? PbpID { get; set; }
        public int? PlpID { get; set; }
        public int? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public string PsbDescription { get; set; }
        public string PloDescription { get; set; }
        public int? returnbags { get; set; }
        public int? TypePacking { get; set; }
        public string TraceabilityID { get; set; }
        public string TypePackingName { get; set; }

        public string BagWeight { get; set; }
        public string BoxBag { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public int? PklByp { get; set; }
        public int? typeArmed { get; set; }
        public int? VrtID { get; set; }

        public int? isRepacking { get; set; }
        public int? CumID { get; set; }
        public string CumNombre { get; set; }
        public int? TypeCut { get; set; }
        public int CecID { get; set; }
        public string RcfIDs { get; set; }
        public string TypeCutNameAcondition { get; set; }
        public string TypeCutName { get; set; }
    }
}
