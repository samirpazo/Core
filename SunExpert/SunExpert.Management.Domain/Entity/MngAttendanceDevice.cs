using System.Collections.Generic;


namespace SunExpert.Management.Domain
{

    public partial class MngAttendanceDevice
    {
        public MngAttendanceDevice()
        {
            //this.HmnWorkerAttendanceDevice = new HashSet<HmnWorkerAttendanceDevice>();
            this.MngAttendance = new HashSet<MngAttendance>();
        }

        public int AtdID { get; set; }
        public string AtdName { get; set; }
        public string AtdIP { get; set; }
        public int AtdPort { get; set; }
        public byte TypeDeviceBrand { get; set; }
        public byte AtdStatus { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
        //public virtual ICollection<HmnWorkerAttendanceDevice> HmnWorkerAttendanceDevice { get; set; }
        public virtual ICollection<MngAttendance> MngAttendance { get; set; }
        //public virtual SecUser SecUser { get; set; }
    }
}
