using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnCard
    {
        public int? CrdID { get; set; }
        public byte? TypeCard { get; set; }

        public string CrdDocumentNumber { get; set; }
        public byte? CrdVersion { get; set; }
        public byte? TypeCode { get; set; }
        public int? NtpID { get; set; }
        public int? CtmID { get; set; }
        public DateTime? CrdAssignmentDate { get; set; }
        public int? UsrAssignmentID { get; set; }
        public byte? CrdStatus { get; set; }
        public byte? SecStatus { get; set; }
        public string CrdCode { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
