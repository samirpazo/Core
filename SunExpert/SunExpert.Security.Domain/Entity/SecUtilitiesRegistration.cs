using System;

namespace SunExpert.Security.Domain
{
    public class SecUtilitiesRegistration
    {
        public int SurID { get; set; }

        public int? PrsID { get; set; }

        public string PrsDocumentNumber { get; set; }
        public byte? TypePersonDocument { get; set; }
        public string PrsDniCheckDigit { get; set; }

        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string NtpName { get; set; }

        public DateTime? NtpBirthDate { get; set; }

        public string BnkName { get; set; }
        public string BnkAccountNumber { get; set; }
        public string BnkCCI { get; set; }

        public string PpnNumberPhone { get; set; }
        public string PemEmail { get; set; }

        public int? SecRegistrationStatus { get; set; }
        public string SurDNIPhoto { get; set; }
        public Byte SurConsentPrivacy { get; set; }
        public Byte SurConsentVeracity { get; set; }
        public Byte SurConsentAbono { get; set; }
        public Byte SurConsentElectronic { get; set; }
        public int? SurPeriod { get; set; }
        public string SurToken { get; set; }
        public DateTime? SurDepositDate { get; set; }
        public string SurCode { get; set; }

        // Auditoría
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}