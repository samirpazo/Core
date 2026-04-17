using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnAccessScheduling
    {
        public int AcsID { get; set; }
        public int NtpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime AcsDate { get; set; }
        public byte? TypeSchedule { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
