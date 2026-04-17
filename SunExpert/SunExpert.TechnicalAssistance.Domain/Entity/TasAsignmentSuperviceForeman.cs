using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasAsignmentSuperviceForeman
    {
        public int AsfID { get; set; }
        public int NtpSuperviceID { get; set; }
        public int NtpForemanID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        //public virtual List<TasAsignmentSuperviceForemanDetail> DetailSuperviceForeman { get; set; }
    }
}
