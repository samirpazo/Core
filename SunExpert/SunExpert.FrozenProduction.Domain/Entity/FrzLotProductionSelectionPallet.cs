using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzLotProductionSelectionPallet
    {
        public int LpsID { get; set; }
        public int? RcfID { get; set; }
        public int? LlpID { get; set; }
        public DateTime LpsDate { get; set; }
        public byte TypeSelectionFrozen { get; set; }
        public byte TypeFrozenCategory { get; set; }
        public byte? TypeFrozenCategoryNew { get; set; }
        public int LpsQuantityJaba { get; set; }
        public decimal LpsWeightPalletNet { get; set; }
        public decimal LpsWeightPalletGross { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        public byte LpsState { get; set; }
        public int PrsID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public byte? TypePalletMate { get; set; }
        public string LpsSurplus { get; set; }
    }
}
