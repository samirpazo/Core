using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzMatureBalancePallet
    {
        public int MbpID { get; set; }
        public int LlpOrigin { get; set; }
        public int LlpID { get; set; }
        public int MbpQuantityJaba { get; set; }
        public DateTime? MbpDate { get; set; }
        public int FtsID { get; set; }
        public int MtpID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public decimal? MbpWeightNew { get; set; }
        public decimal? MbpWeightOld { get; set; }
        public int LpsID { get; set; }
        public string LpsHistory { get; set; }
        public byte? TypePalletMate { get; set; }
    }
}
