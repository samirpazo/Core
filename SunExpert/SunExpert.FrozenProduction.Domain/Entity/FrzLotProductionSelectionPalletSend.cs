using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzLotProductionSelectionPalletSend
    {
        public int LlpID { get; set; }
        public DateTime LlpDate { get; set; }
        public byte TypeSelectionFrozen { get; set; }
        public byte TypeFrozenCategory { get; set; }
        public int LlpQuantityJaba { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        public byte LlpState { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public byte? TypePalletMate { get; set; }

        public decimal LlpWeight { get; set; }
        public decimal LlpWeightOriginalNet { get; set; }
        public decimal LlpWeightOriginalGross { get; set; }
        public int FtsID { get; set; }
        public byte TypeDestiny { get; set; }
        public int PrsID { get; set; }
        public int LlpOrigintc { get; set; }
        public byte LlpIsPartition { get; set; }

        public byte? LlpOriginStage { get; set; }

        ////
        ///
        public int? IsConditioned { get; set; }
        public byte? TypeCategoryFrozen { get; set; }
    }
}
