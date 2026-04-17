using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzLotProductionSelectionPalletCE
    {
        public int LpsID { get; set; }
        public int? RcfID { get; set; }
        public int? LlpID { get; set; }
        public DateTime? LpsDate { get; set; }
        public string PrfYualino { get; set; }

        public byte? TypeSelectionFrozen { get; set; }
        public byte? TypeFrozenCategory { get; set; }
        public byte? TypeFrozenCategoryNew { get; set; }
        public string TypeFrozenCategoryNewName { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public int? LpsQuantityJaba { get; set; }
        public decimal? LpsWeightPalletNet { get; set; }
        public decimal? LpsWeightPalletGross { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public byte? LpsState { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? PrsID { get; set; }
        public int? LlpCorrelative { get; set; }
        public string PrfYuliano { get; set; }
        public int? StockJaba { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public string TypeDestination { get; set; }
        public int? BusyDolls { get; set; }
        public byte? TypeProcess { get; set; }
        public decimal? LlpWeightOriginalNet { get; set; }
        public decimal? ToAverageWeightJabaN { get; set; }
        public decimal? CantPorC { get; set; }
        public decimal? AverageKgJaba { get; set; }
    }
}
