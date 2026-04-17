using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingCreateBins
    {
        public int PcbID { get; set; }
        public int PcbNumber { get; set; }
        public byte PcbStatus { get; set; }
        public int TrnID { get; set; }


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
