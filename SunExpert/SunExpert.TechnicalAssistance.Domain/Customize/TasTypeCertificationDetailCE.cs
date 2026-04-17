using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasTypeCertificationDetailCE
    {
        public int TcdID { get; set; }
        public string TcdDescription { get; set; }
        public int? TcID { get; set; }
        public string TcDescription { get; set; }
        public int TcdDuration { get; set; }
        public byte? TcStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
