using System;

namespace SunExpert.ExternalTrade.Domain.Entity
{
    public class ExtTypeTransportLine
    {
        public int TtlID { get; set; }
        public string TtlName { get; set; }
        public byte TtlStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
