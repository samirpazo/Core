using System;

namespace Sunexpert.FreshProduction.Domain.Customize.PrfLayette
{
    public class PrfLayetteDetailOnFloorCE
    {
        public int? LydID { get; set; }
        public int? LytID { get; set; }
        public int? LlpID { get; set; }
        public byte? TypeQualityLayette { get; set; }
        public byte? LydPosition { get; set; }
        public byte? LydState { get; set; }
        public byte? LydFrozen { get; set; }
        public int? LypID { get; set; }
        public byte? TypePallet { get; set; }
        public byte? TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public int? LlpQuantityJaba { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte? LlpState { get; set; }
        public int? VrtID { get; set; }
        public decimal? WeightAverageParihuela { get; set; }
        public DateTime? LlpDate { get; set; }
        public string TypeCertificationName { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public int? ScfId { get; set; }


        public int? RcfID { get; set; }
        public string RcfCode { get; set; }

        public int? TnkNumberTreatment { get; set; }
        public DateTime? DateEndCooling { get; set; }
        public bool? IsCold => (DateEndCooling > DateTime.Now);

    }
}
