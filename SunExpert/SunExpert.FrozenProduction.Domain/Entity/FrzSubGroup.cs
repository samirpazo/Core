using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzSubGroup
    {
        public int FsgID { get; set; }
        public int TypeGroup { get; set; }
        public string FsgName { get; set; }
        public byte FsgStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
