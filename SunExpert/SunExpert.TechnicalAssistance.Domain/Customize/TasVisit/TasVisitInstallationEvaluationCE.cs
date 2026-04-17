using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVisitInstallationEvaluationCE
    {
        public int IneID { get; set; }
        public int? VstID { get; set; }
        public byte? TypeInstallation { get; set; }
        public string TypeInstallationName { get; set; }
        public byte? IneStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string DateVisit { get; set; }
        public string StrStatus { get; set; }
        public Guid? UUID { get; set; }
    }
}
