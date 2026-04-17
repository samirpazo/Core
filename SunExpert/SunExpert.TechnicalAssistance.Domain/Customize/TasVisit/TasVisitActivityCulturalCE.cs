using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVisitActivityCulturalCE
    {
        public int AcuID { get; set; }
        public string AcuObservation { get; set; }
        public int? VstID { get; set; }
        public byte? TypeActivity { get; set; }
        public string TypeActivityName { get; set; }
        public byte? AcuStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int Line { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? VstDate { get; set; }
    }
}
