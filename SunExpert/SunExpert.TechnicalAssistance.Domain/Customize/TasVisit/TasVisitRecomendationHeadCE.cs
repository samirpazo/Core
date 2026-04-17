using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize.TasVisit
{
    public class TasVisitRecomendationHeadCE
    {
        public int RchID { get; set; }
        public string RchNote { get; set; }
        public byte SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int VstID { get; set; }

        public int CountProduct { get; set; }
        public string ConcatProducts { get; set; }
        public Guid? UUID { get; set; }
    }
}
