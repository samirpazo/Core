using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzSelectionGreenPallet
    {
        public int FspID { get; set; }
        public byte FspStatus { get; set; }
        public byte FsgTypeDiscart { get; set; }
        public int QuantitysJaba { get; set; }
        public int TrnID { get; set; }
        public int RcfID { get; set; }
        public int TypeCultive { get; set; }
        public int TypePallet { get; set; }
        public byte TypeFrozenCategory { get; set; }
        public byte TypeSelectionFrozen { get; set; }
        public decimal WeightsJaba { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public string RcfIDs { get; set; }
        public string FsgIDs { get; set; }
        public int VrtID { get; set; }
        public decimal WeightPalletGross { get; set; }
        public byte TypeCrop { get; set; }
    }
}
