using System;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtLiquidationDetailCE
    {
        public int EldID { get; set; }
        public int ExlID { get; set; }
        public byte TypePresentation { get; set; }
        public byte TypeCaliber { get; set; }
        public int ExdAmountBoxes { get; set; }
        public decimal ExdPrice { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
