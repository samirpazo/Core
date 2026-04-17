using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPaymentSlipsCE
    {
        public int PspID { get; set; }
        public string PspUserDNI { get; set; }
        public int PspYear { get; set; }
        public string PspMonth { get; set; }
        public string PspWeek { get; set; }
        public string PspPaymentSlip { get; set; }
        public int PspType { get; set; }
        public byte PspReceived { get; set; }
        public DateTime? PspDateReceived { get; set; }
        public int PspViewCounter { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string PspTypeName { get; set; }
        public string PspDisplayName { get; set; }
    }
}
