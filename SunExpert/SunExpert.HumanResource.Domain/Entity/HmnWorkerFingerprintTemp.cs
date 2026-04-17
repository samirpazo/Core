using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnWorkerFingerprintTemp
    {
        public int WftID { get; set; }
        public string DNI { get; set; }
        public byte? WftStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrUpdateID { get; set; }
        public int WfpTypeFinger { get; set; }
        public string NtpValue { get; set; }
    }
}
