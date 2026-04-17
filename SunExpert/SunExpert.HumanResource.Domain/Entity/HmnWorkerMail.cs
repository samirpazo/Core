using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnWorkerMail
    {
        public int WkrID { get; set; }
        public int MacID { get; set; }
        public System.DateTime WkmAssignateDate { get; set; }
        public byte WkmReciveBirthday { get; set; }
        public byte SecStatus { get; set; }
        public int UsrID { get; set; }
        public Nullable<System.DateTime> SecDate { get; set; }
        //public virtual MngMail MngMail { get; set; }
    }
}
