using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLayetteDetailCE
    {
        public int LydID { get; set; }
        public int LlpID { get; set; }
        public int LlpQuantityJaba { get; set; }
        public string RcfID { get; set; }
        public byte TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public byte TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int VrtID { get; set; }
        public string VrtName { get; set; }
        public int LydPositionInitial { get; set; }
        public int LydPositionFin { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public int? LypID { get; set; }
        public string LypDescription { get; set; }
        public DateTime? SecCreate { get; set; }

    }
}
