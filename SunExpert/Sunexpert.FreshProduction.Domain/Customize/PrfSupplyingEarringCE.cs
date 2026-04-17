using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfSupplyingEarringCE
    {

        public int LlpID { get; set; }
        public string RcfID { get; set; }
        public DateTime? LlpDate { get; set; }
        public int LlpQuantityJaba { get; set; }
        public int LppQuantityJaba { get; set; }
        public string TypeCaliberName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
        public string InProcess { get; set; }
        public int xCount { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public string IsReworkType { get; set; }

        //Leyner
        public string TypeBsnLineName { get; set; } //Antes TypeNegociationText
        public string DateTreatment { get; set; }
        public int? LppID { get; set; }
        public int? NumberGirdle { get; set; }
        public string TypePalletName { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public string TypeDestinyPreciseName { get; set; }
        public string ScfCode { get; set; }
        public DateTime? SupplyDate { get; set; }

    }
}
