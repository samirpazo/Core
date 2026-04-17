using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class PrfLayetteIncidenceCE
    {
        public int LinID { get; set; }
        public int Canastilla { get; set; }
        public string LinReason { get; set; }
        public string LinDescription { get; set; }
        public DateTime LinStarTime { get; set; }
        public DateTime LinEndTime { get; set; }
        public int? IncidenceID { get; set; }
        public int SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
