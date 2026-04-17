using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnPersonnelNotSubjectsCE
    {
        public int PnsID { get; set; }
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public int PstID { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string PstName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

    }
}
