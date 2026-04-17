namespace SunExpert.Management.Domain
{
    public class MngAttendanceDeviceCE
    {
        public int AtdID { get; set; }
        public string AtdName { get; set; }
        public string AtdIP { get; set; }
        public int AtdPort { get; set; }
        public byte TypeDeviceBrand { get; set; }
        public byte AtdStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
