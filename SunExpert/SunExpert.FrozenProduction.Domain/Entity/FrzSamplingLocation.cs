using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzSamplingLocation
    {
        public int SplID { get; set; }
        public byte TypeCultive { get; set; }
        public string SplName { get; set; }
        public byte SplStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }


    }
}
