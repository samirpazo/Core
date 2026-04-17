using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasCertificationScheduleCE
    {
        public int CsID { get; set; }
        public int TcID { get; set; }
        public int TcdID { get; set; }
        public string Certification { get; set; }

        public byte? CsScheduleStatus { get; set; }

        public string Adenda { get; set; }
        public DateTime CsDate { get; set; }
        public byte CsStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
