using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasCertificationProducer
    {
        public int CpID { get; set; }
        public int PrdID { get; set; }
        public int FagID { get; set; }
        public int CsID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
