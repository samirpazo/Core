using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzLotProductionSelectionPalletSendPrintQrCE
    {
        public int LlpID { get; set; }
        public int? LlpCorrelative { get; set; }
        public string LlpName { get; set; }
        public int? LlpQuantityJaba { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string VrtName { get; set; }
        public byte? TypeDestiny { get; set; }
        public decimal? WpbWeightNet { get; set; }
        public decimal? LlpWeightOriginalNet { get; set; }
        public int? StatusMaduration { get; set; }
        public DateTime? SecCreate { get; set; }

        public string LpsSurplus { get; set; }
        public string TypeZonName { get; set; }
        public string PrfYuliano { get; set; }
        public decimal? BrixValue { get; set; }
        public byte? TypeCategoryFrozen { get; set; }
        public string TypeCategoryFrozenFullName { get; set; }
    }
}
