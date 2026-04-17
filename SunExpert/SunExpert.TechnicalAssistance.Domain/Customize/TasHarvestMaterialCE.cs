using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasHarvestMaterialCE
    {
        public int HmaID { get; set; }
        public int DedID { get; set; }
        public string ArtID { get; set; }
        public string HmaDescription { get; set; }
        public string ArticleName { get; set; }
        public byte HmaStatus { get; set; }
        public byte SecStatus { get; set; }

        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string MtrMaterial { get; set; }
    }
}
