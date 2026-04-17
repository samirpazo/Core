using System;

namespace SunExpert.Management.Domain
{
    public partial class MngVisit
    {
        public int VstID { get; set; }
        public int NtpID { get; set; }
        public int CcoID { get; set; }
        public System.DateTime VstDate { get; set; }
        public System.DateTime VstInitDate { get; set; }
        public Nullable<System.DateTime> VstEndDate { get; set; }
        public Nullable<int> CrdID { get; set; }
        public Nullable<System.DateTime> VstCardAssignDate { get; set; }
        public Nullable<int> UsrCardAssignID { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
    }
}
