using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnVacationsListCE
    {
        public DateTime? CtrAdmissionDate { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string TypePayrollName { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public string Periodo { get; set; }
        public int? PstBossID { get; set; }
        public int? VacationDays { get; set; }
        public int? NtpID { get; set; }
    }
}
