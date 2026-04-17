using System;

namespace SunExpert.Security.Domain
{
    public class SecUserCE
    {
        public int UsrID { get; set; }
        public string UsrName { get; set; }
        public string UsrPassword { get; set; }
        public byte UsrPasswordChange { get; set; }
        public int? NtpID { get; set; }
        public int? AreID { get; set; }
        public string AreName { get; set; }
        public DateTime? CtrEndDate { get; set; }
        public int? PrsID { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public byte UsrStatus { get; set; }
        public string UsrStatusText { get; set; }
        public byte SecStatus { get; set; }
        public int UssID { get; set; }
        public string UssUserCode { get; set; }
        public DateTime? ExpirationDate { get; set; }

    }
}
