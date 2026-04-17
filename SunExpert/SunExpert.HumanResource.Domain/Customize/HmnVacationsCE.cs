using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnVacationsCE
    {
        public int VctID { get; set; }
        public DateTime? VctDateInit { get; set; }
        public DateTime? VctDateEnd { get; set; }
        public DateTime? CtrAdmissionDate { get; set; }
        public string VctObservation { get; set; }
        public string VctPeriod { get; set; }
        public int? NtpID { get; set; }
        public int? PstBossID { get; set; }
        public int? VctBalance { get; set; }
        public byte SecStatus { get; set; }
        public int? VctStatus { get; set; }
        public int? VctStatusRRHH { get; set; }
        public byte? VctApproved { get; set; }
        public int? VctDays { get; set; }
        public int? CountDetail { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public string ItemsDetail { get; set; }
        public string VctApprovedName { get; set; }
        public string TypePayrollName { get; set; }
        public string VctStatusName { get; set; }
        public int UsrCreateID { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
    }
}
