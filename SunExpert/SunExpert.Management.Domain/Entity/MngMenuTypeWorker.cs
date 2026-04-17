using System;

namespace SunExpert.Management.Domain
{
    public partial class MngMenuTypeWorker
    {
        public int MnwID { get; set; }
        public Nullable<int> WkrID { get; set; }
        public Nullable<int> MntID { get; set; }
        public Nullable<System.DateTime> MnwValidityInit { get; set; }
        public Nullable<System.DateTime> MnwValidityEnd { get; set; }
        public string MnwReason { get; set; }
        public Nullable<byte> MnwStatus { get; set; }
        public Nullable<int> UsrID { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
    }
}
