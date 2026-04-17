using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzExportPalletDetail
    {
        public int EpdID { get; set; }
        public int ExpID { get; set; }
        public int RcfID { get; set; }
        public int FagID { get; set; }
        public int EpdQuantityBoxes { get; set; }
        public decimal EpdQuantityTotalWeighBox { get; set; }
        public byte TypeSelectionFrozen { get; set; }
        public byte TypeFrozenCategory { get; set; }
        public int LpsID { get; set; }
        public int LlpID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        public virtual FrzExportPallet FrzExportPallet { get; set; }
    }
}
