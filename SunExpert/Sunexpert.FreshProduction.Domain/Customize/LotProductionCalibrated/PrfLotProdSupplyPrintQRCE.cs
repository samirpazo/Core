namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdSupplyPrintQRCE
    {

        public int LlpID { get; set; }
        public string LlpName { get; set; }
        public int? LlpQuantityJaba { get; set; }
        public string TypeDestinyName { get; set; }
        public string TypePalletName { get; set; }
        public string TypeCaliberName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string VrtName { get; set; }
        public byte? TypeDestiny { get; set; }
        public string RcfNumberHarvestGuide { get; set; }
        public string RcfID { get; set; }
        public string ScfCode { get; set; }

        public int? xCount { get; set; }


        public int? NumberGirdle { get; set; }
        public byte? Process { get; set; }
        public string TypeBsnLineName { get; set; }
        public string TypeDestinyPreciseName { get; set; }
        //public string ProcessName { get; set; }



        //public virtual List<PrfLotProdSupplyPrintDetailQRCE> itemsDetail { get; set; }
        //Para detalle
        //public int? RfcID { get; set; }
        //public int? LppID { get; set; }
        //public int? LppQuantityJaba { get; set; }
        //public string TypeCropName { get; set; }
        //public string TcDescription { get; set; }

    }
}
