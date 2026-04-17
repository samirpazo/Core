using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnVacations
    {
        public int VctID { get; set; }
        public DateTime? VctDateInit { get; set; }
        public DateTime? VctDateEnd { get; set; }
        public string VctObservation { get; set; }
        public string VctPeriod { get; set; }
        public int? PstBossID { get; set; }
        public int? VctStatus { get; set; }
        public int? NtpID { get; set; }
        public int? VctDays { get; set; }
        public byte VctApproved { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
