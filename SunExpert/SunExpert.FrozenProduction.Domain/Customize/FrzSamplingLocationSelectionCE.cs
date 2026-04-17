namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzSamplingLocationSelectionCE
    {
        public int SlsID { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public string SlsAbbreviation { get; set; }
        public string SlsName { get; set; }
        public string SlsDisinfectant { get; set; }
        public string SlsDetergent { get; set; }
        public string SlsChlorineInmersionTime { get; set; }
        public string SlsTsunamiInmersionTime { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
