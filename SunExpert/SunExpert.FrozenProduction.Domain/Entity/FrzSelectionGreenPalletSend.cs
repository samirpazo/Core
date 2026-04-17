using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzSelectionGreenPalletSend
    {
        public int FssID { get; set; }
        public int FspID { get; set; }
        public int QuantitysJaba { get; set; }
        public decimal WeightsJabas { get; set; }
        public byte FssStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
