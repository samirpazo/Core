using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzSelectionGreen
    {
        public int FsgID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public byte SecStatus { get; set; }
        public byte FsgStatus { get; set; }
        public int TrnID { get; set; }
        public int TypeCultive { get; set; }
        public int TypeSelectionFrozen { get; set; }
        public int TypeFrozenCategory { get; set; }
        public int RcfID { get; set; }
        public int ClpID { get; set; }
        public decimal WeightJaba { get; set; }
        public int FsgTypeDiscart { get; set; }
        public int QuantityJaba { get; set; }
        public int VrtID { get; set; }
        public int TypeCrop { get; set; }
    }
}
