using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnWorkerFingerprint
    {
        public int WfpID { get; set; }
        public byte? WfpTypeFinger { get; set; }
        public int? NtpID { get; set; }
        public string NtpValue { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
