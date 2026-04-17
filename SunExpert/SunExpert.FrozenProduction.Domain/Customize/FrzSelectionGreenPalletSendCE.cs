using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzSelectionGreenPalletSendCE
    {
        public int FssID { get; set; }
        public int? FsgID { get; set; }
        public int? QuantityJaba { get; set; }
        public decimal? WeightJaba { get; set; }
        public byte? FssStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? QuantityJabaOld { get; set; }
    }
}
