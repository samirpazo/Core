using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzSamplingLocationCE
    {
        public int SplID { get; set; }
        public byte TypeCultive { get; set; }
        public string SplName { get; set; }
        public byte SplStatus { get; set; }
        public string SplStatusName { get; set; }
        public string SplStatusColor { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }


        public string HasTreatment { get; set; }
        public string TtmDate { get; set; }
    }
}
