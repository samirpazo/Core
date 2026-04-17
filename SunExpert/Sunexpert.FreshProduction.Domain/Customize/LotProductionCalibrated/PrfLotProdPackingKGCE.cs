using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdPackingKGCE
    {

        public int? RcfID { get; set; }
        public decimal? SpdWeightAverageLot { get; set; }
        public int? SpdCountParihuela { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public DateTime? TnrDateBegin { get; set; }


        public string TypeCaliberName { get; set; }
        public string TypeCropName { get; set; }
        public string VrtName { get; set; }
        public int xCount { get; set; }
    }
}
