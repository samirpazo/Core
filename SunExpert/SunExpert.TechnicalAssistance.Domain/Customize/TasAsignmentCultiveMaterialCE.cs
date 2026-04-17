using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasAsignmentCultiveMaterialCE
    {
        public int CultArcID { get; set; }
        public int ArcID { get; set; }
        public int CultID { get; set; }
        public string ArcDescription { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
