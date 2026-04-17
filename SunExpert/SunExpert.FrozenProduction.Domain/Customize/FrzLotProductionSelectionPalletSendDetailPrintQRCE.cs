namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzLotProductionSelectionPalletSendDetailPrintQRCE
    {
        public int? RcfID { get; set; }
        public int? LpsID { get; set; }
        public int? LlpQuantityJaba { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public string VrtName { get; set; }
        public string PrdCardName { get; set; }
        public string FagName { get; set; }
        public string FltName { get; set; }
        public string TcDescription { get; set; }
        public string ZonName { get; set; }
        public string TypeZonLocationName { get; set; }
        public string PrfYuliano { get; set; }

        public int? LlpCorrelative { get; set; }
        public byte? LlpOriginStage { get; set; }

        public decimal? WpbWeightNet { get; set; }
        public decimal? LlpWeightOriginalNet { get; set; }

        public string RcfDateCalibrated { get; set; }
        public string RcfDateReception { get; set; }

        public decimal? DryMaterial { get; set; }
        public decimal? PercentBrix { get; set; }
        public string Certificate { get; set; }
    }
}
