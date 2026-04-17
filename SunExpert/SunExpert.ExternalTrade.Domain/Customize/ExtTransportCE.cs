using System;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtTransportCE
    {
        public int TrpID { get; set; }
        public int TrlID { get; set; }
        public string TrpName { get; set; }
        public byte TrpStatus { get; set; }
        public string TrpStatusName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
