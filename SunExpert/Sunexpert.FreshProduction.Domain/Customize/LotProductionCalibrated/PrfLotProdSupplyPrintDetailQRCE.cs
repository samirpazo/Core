namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdSupplyPrintDetailQRCE
    {
        //Para detalle
        public int? RcfID { get; set; }
        public string RcfCode { get; set; }//
        public int? LppID { get; set; }
        public int? LppQuantityJaba { get; set; }
        public string TypeCaliberName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeDestinyName { get; set; }
        public string VrtName { get; set; }
        public string PrdCardName { get; set; }
        public string FagName { get; set; }
        public string FltName { get; set; }
        public string TcDescription { get; set; }



        public string ZonName { get; set; }
        public decimal? WbbWeightAverage { get; set; }
        public decimal? WbbNetWeight { get; set; }
        public string FltCodSenasa { get; set; }
        public string LppPosition { get; set; }
        public string TypeZonLocationName { get; set; }
        public string PrintCreate { get; set; }
        public string NtpName { get; set; }


        public int? LlpID { get; set; }
        public string CodSenasa { get; set; }
    }
}
