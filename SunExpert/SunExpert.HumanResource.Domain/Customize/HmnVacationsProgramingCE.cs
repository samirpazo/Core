using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnVacationsProgramingCE
    {
        public int VcpID { get; set; }
        public string NtpFullName { get; set; }
        public string TypePayrollName { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string VcpPeriod { get; set; }
        public DateTime? CtrAdmissionDate { get; set; }
        public int VcpDays { get; set; }
        public int? PstBossID { get; set; }
        public int NtpID { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
