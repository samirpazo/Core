using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity.Visit
{
    public class TasVisitActivityCultural
    {
        public int AcuID { get; set; }
        public string AcuObservation { get; set; }
        public int VstID { get; set; }
        public byte? TypeActivity { get; set; }
        public byte? AcuStatus { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; } = DateTime.Now;
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public Guid? UUID { get; set; }
        public virtual TasVisit TasVisit { get; set; }
    }
}
