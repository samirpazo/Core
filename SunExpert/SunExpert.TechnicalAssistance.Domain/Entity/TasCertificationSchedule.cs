using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasCertificationSchedule
    {
        public int CsID { get; set; }
        public int TcID { get; set; }
        public int TcdID { get; set; }
        public DateTime CsDate { get; set; }
        public byte CsStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
