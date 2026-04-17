using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdCalibratedKGCE
    {
        public int? RcfID { get; set; }
        public decimal? LppWeightAverageLot { get; set; }
        public int? LppCountParihuela { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public string TypeCaliberName { get; set; }
        public DateTime? TnrDateBegin { get; set; }

        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
        public byte? LlpState { get; set; }
    }
}
