namespace SunExpert.HumanResource.Domain
{
    public partial class HmnWorkerAttendanceDevice
    {
        public int AtdID { get; set; }
        public int WkrID { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
        //public virtual MngAttendanceDevice MngAttendanceDevice { get; set; }
        //public virtual SecUser SecUser { get; set; }
    }
}
