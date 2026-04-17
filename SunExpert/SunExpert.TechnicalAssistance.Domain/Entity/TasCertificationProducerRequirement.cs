using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasCertificationProducerRequirement
    {
        public int CprID { get; set; }
        public int CpID { get; set; }
        public int CrqID { get; set; }
        public string CprObservation { get; set; }
        public byte CprMeets { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
