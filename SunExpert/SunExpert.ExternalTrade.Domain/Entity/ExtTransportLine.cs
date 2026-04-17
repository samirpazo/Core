using System;

namespace SunExpert.ExternalTrade.Domain.Entity
{
    public class ExtTransportLine
    {
        public int TrlID { get; set; }
        public byte TypeTypeTransportLine { get; set; }
        public string TrlName { get; set; }
        public byte TrlStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
