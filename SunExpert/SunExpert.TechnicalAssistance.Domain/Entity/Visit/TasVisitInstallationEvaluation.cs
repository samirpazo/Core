using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity.Visit
{
    public class TasVisitInstallationEvaluation
    {
        public virtual TasVisit TasVisit { get; set; }
        public int IneID { get; set; }
        public int VstID { get; set; }
        public byte? TypeInstallation { get; set; }
        public byte? IneStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; } = DateTime.Now;
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public Guid? UUID { get; set; }
    }
}
