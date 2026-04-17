using System;

namespace SunExpert.Management.Domain
{
    public partial class MngAccessTemperature
    {
        public int ActID { get; set; }
        public Nullable<int> NtpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public decimal ActTemperature { get; set; }
        public System.DateTime ActDate { get; set; }
        public Nullable<int> MahID { get; set; }
        public string ActObservation { get; set; }
        public string ActMonitoringName { get; set; }
        public Nullable<int> UsrID { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
        public virtual MngAccessHistory MngAccessHistory { get; set; }
        //public virtual SecUser SecUser { get; set; }
    }
}
