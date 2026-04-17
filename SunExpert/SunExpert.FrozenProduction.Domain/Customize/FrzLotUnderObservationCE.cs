using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzLotUnderObservationCE
    {
        public int? RcfID { get; set; }
        public string PrdCardName { get; set; }
        public string FagName { get; set; }
        public string FltName { get; set; }
        public string VrtName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeServiceName { get; set; }
        public DateTime? RcfDateReception { get; set; }
        public string RcfNumberHarvestGuide { get; set; }
        public string RcsNumberHarvestGuideV { get; set; }
        public string RcfNumberReferralGuide { get; set; }
        public decimal? RcfWeightGuide { get; set; }
        public string TypeProcessingPlantName { get; set; }
        public decimal? WbbGrossWeight { get; set; }
        public int? AmountJabasWeigh { get; set; }
        public decimal? WbbNetWeight { get; set; }


        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }

    }
}
