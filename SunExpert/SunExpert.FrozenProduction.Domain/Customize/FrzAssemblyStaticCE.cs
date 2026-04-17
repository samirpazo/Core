using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzAssemblyStaticCE
    {
        public int FasID { get; set; }

        public string FasDescription { get; set; }
        public int NumberBags { get; set; }
        public decimal WeightAverageBags { get; set; }
        public decimal WeightNetBags { get; set; }
        public byte SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int UsrCreateID { get; set; }
        public byte FasStatus { get; set; }
        public int? ClpID { get; set; }
        public string LncDescription { get; set; }
        public string DateCreate { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }

        public int? TrnID { get; set; }
        public int? TypeCultive { get; set; }

        public int? ColorID { get; set; }
        public int? CumID { get; set; }
        public DateTime? FasHour { get; set; }
        public int? FasCarNumber { get; set; }
        public string CumNombre { get; set; }
        public string CbdBrans { get; set; }
        public string TypeCutName { get; set; }
        public string FasIDt { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtDescription { get; set; }
        public string TypeCarConditionedName { get; set; }
        public int? TypeCarConditioned { get; set; }
    }
}
