using System;

namespace SunExpert.Management.Domain
{
    public partial class MngAccessScheduling
    {
        public Nullable<int> NtpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public System.DateTime AcsDate { get; set; }
        public byte TypeSchedule { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
    }
}
