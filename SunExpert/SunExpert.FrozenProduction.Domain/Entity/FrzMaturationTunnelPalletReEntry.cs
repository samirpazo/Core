using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzMaturationTunnelPalletReEntry
    {
        public int MprID { get; set; }
        public int MtpID { get; set; }
        public int MptQuantityJaba { get; set; }
        public decimal MptWeight { get; set; }
        public decimal MptWeightOld { get; set; }
        public int FtsID { get; set; }
        public int LlpID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
