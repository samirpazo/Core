using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnVacationsListEventCE
    {
        public string NtpFullName { get; set; }
        public string TypePayrollName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime? CtrAdmissionDate { get; set; }
        public DateTime? VcdDateInit { get; set; }
        public DateTime? VcdDateEnd { get; set; }
    }
}
