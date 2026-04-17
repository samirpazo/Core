using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnPublicRecruitment
    {
        public int PmaID { get; set; }
        public int MrcID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string NtpName { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public DateTime NtpBirthDate { get; set; }
        public byte TypeSex { get; set; }
        public string PpnNumberPhone { get; set; }
        public string PemEmail { get; set; }
        public string PadAddress { get; set; }
        public string PositionIDsJSON { get; set; }
        public byte PmaStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}