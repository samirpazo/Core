using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDamageFlawCultiveCE
    {
        public int DfcID { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public string DfcName { get; set; }
        public string DfcAbbreviation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string DfcImage { get; set; }
        public int? DfcTolerance { get; set; }
    }
}
