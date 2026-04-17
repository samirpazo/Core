using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfTraceabilityEuropaCE
    {

        public int? OrdID { get; set; }
        public string CardName { get; set; }
        public string PlsNumberContainer { get; set; }
        public string ItemName { get; set; }
        public decimal? PltWeightNet { get; set; }
        public DateTime? PltDate { get; set; }
        public string TypeDestinyPacking { get; set; }
        public byte? TypeCaliber { get; set; }
        public int? VrtID { get; set; }
        public byte? TypeCrop { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeOrigin { get; set; }
        public string PldFruitxBoxe { get; set; }
        public int? UwoMaterialListNumberBoxes { get; set; }
        public int? FagID { get; set; }
        public string PltIDFormat { get; set; }
        public string RcfIDFormat { get; set; }
        public int? RcfID { get; set; }
        public int? RcfIDrepresentative { get; set; }
        public int? PltID { get; set; }



        public string RcfNumberHarvestGuide { get; set; }
        public string RcfNumberReferralGuide { get; set; }
        public int? RcsID { get; set; }
        public decimal? RcfWeightGuide { get; set; }
        public string RcfSunshineSeal { get; set; }
        public string RcfSenasaSeal { get; set; }
        public int? AmountJabasWeigh { get; set; }
        public int? RcfQuantityEstimate { get; set; }
        public int? RcfQuantityHarvester { get; set; }
        public int? RcfQuantityForeman { get; set; }
        public decimal? WbbNetWeight { get; set; }
        public decimal? WbbWeightAverage { get; set; }

        public byte? TypeAlert { get; set; }
        public byte? TypeCharge { get; set; }
        public DateTime? RcfDateCalibrated { get; set; }
        public DateTime? RcfDateCalibratedInitial { get; set; }
        public int? TrnID { get; set; }
        public int? TrpID { get; set; }
        public int? PrdID { get; set; }
        public int? PrsID { get; set; }
        public string PrdCardCode { get; set; }
        public string PrdCardName { get; set; }
        public string FagName { get; set; }
        public string FagAddress { get; set; }
        public int? FltID { get; set; }
        public string FltCode { get; set; }
        public string FltAlias { get; set; }
        public string FltName { get; set; }
        public string FltCodSenasa { get; set; }
        public int? ZonID { get; set; }
        public string ZonName { get; set; }




        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeOriginName { get; set; }
        public string TypeCaliberName { get; set; }
        public string TypeAlertName { get; set; }
        public string TypeAlertHelper { get; set; }
        public string TypeChargeName { get; set; }
        public string VrtName { get; set; }




        public int? LdhID { get; set; }
        public decimal? LdhDiscartTotal { get; set; }
        public decimal? LdhDiscartTotalPerce { get; set; }
        public int? LdhQuantityShows { get; set; }
        public decimal? LdhWeightExportable { get; set; }
        public int? AlbID { get; set; }
        public double? AlbQuantityKg { get; set; }
        public DateTime? RcsDateHarvestSchedule { get; set; }
        public DateTime? TnrDateBegin { get; set; }
        public DateTime? TrnDateEnd { get; set; }
        public string TrpName { get; set; }



        public decimal? BrxMin { get; set; }
        public decimal? BrxMax { get; set; }
        public int? VstMade { get; set; }
        public string BrxColor { get; set; }



        public int? CocID { get; set; }
        public DateTime? CocDateBegin { get; set; }
        public DateTime? CocDateEnd { get; set; }
        public string CcdTemperatureEnvironment { get; set; }
        public string CcdTemperaturePulpe { get; set; }




        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFinal { get; set; }




    }
}
