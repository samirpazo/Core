using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnContractListCertificated
    {
        public int? AgtID { get; set; }
        public int AmsID { get; set; }
        public DateTime? AmsStartDateMovement { get; set; }
        public DateTime? AmsEndDateMovement { get; set; }
        public int WkrID { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string NtpName { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string NtpFullName { get; set; }
        public DateTime? SecCreate { get; set; }

    }
}
