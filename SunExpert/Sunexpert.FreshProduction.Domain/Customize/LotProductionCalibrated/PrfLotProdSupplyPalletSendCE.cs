using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdSupplyPalletSendCE
    {

        public string RcfID { get; set; }

        public int? LlpID { get; set; }
        public int? LlpQuantityJaba { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public byte? TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public string RcfNumberHarvestGuide { get; set; } //Guia de Cosecha
        public decimal? WeightAverageParihuela { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public string ScfCode { get; set; }
        public string Certifications { get; set; }
        public int StatusM { get; set; }
        public int StatusFsm { get; set; }

        public int? NumberGirdle { get; set; }
        public string TypeBsnLineName { get; set; }
        public DateTime? SecCreate { get; set; }
        public string TypeDestinyPreciseName { get; set; }
        public byte? TypeBsnLine { get; set; }
        public int? ScfId { get; set; }
    }
}
