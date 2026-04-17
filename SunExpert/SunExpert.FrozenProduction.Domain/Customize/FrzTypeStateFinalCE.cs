using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzTypeStateFinalCE
    {
        public int? TsfID { get; set; }
        public int? DedID { get; set; }
        public int? Position { get; set; }
        public string TsfDescription { get; set; }
        public byte? SecStatus { get; set; }
        public byte? TsfStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string TsfHelper { get; set; }
        public int? TsfTimeCold { get; set; }
    }
}
