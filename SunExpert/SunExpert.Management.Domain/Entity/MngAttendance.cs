using System;

namespace SunExpert.Management.Domain
{
    public partial class MngAttendance
    {
        public int AttID { get; set; }
        public int WkrID { get; set; }
        public int AtdID { get; set; }
        public byte TypeAttendance { get; set; }
        public DateTime AttTime { get; set; }
        public DateTime AttSincronizateDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
