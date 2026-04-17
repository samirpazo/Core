using System;

namespace SunExpert.Management.Domain
{

    public partial class MngCard
    {
        public int CrdID { get; set; }
        public byte TypeCard { get; set; }
        public string CrdDocumentNumber { get; set; }
        public byte CrdVersion { get; set; }
        public byte TypeCode { get; set; }
        public string CrdCode { get; set; }
        public Nullable<int> NtpID { get; set; }
        public Nullable<int> CtmID { get; set; }
        public Nullable<System.DateTime> CrdAssignmentDate { get; set; }
        public Nullable<int> UsrAssignmentID { get; set; }
        public System.DateTime CrdDate { get; set; }
        public int UsrID { get; set; }
        public byte CrdStatus { get; set; }
        public byte SecStatus { get; set; }
        //public virtual SecUser SecUser { get; set; }
    }
}
