namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzConfigurationFrozenCE
    {
        public int CgfID { get; set; }
        public byte CgfValidateHeavy { get; set; }
        public byte CgfValidateCratesForeman { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string CgfValidateHeavyName { get; set; }
        public string CgfValidateCratesForemanName { get; set; }
    }
}
