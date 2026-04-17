namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzDamageFlawCultive
    {
        public int DfcID { get; set; }
        public byte TypeCultive { get; set; }
        public string DfcName { get; set; }
        public string DfcAbbreviation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public string DfcImage { get; set; }
        public int? DfcTolerance { get; set; }
    }
}
