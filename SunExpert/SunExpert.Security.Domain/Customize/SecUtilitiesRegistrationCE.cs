using System;

namespace SunExpert.Security.Domain
{
    public class SecUtilitiesRegistrationCE
    {
        public int SurID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public byte? TypePersonDocument { get; set; }
        public string PrsDniCheckDigit { get; set; }

        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string NtpName { get; set; }

        public DateTime NtpBirthDate { get; set; }

        public int? IsRegistered { get; set; }

        public string BnkName { get; set; }
        public string BnkAccountNumber { get; set; }
        public string BnkCCI { get; set; }

        public string PpnNumberPhone { get; set; }
        public string PemEmail { get; set; }

        public int SecRegistrationStatus { get; set; }
        public string SecRegistrationStatusName { get; set; }
        public int PrsID { get; set; }
        public string SurDNIPhoto { get; set; }
        public Byte SurConsentPrivacy { get; set; }
        public Byte SurConsentVeracity { get; set; }
        public Byte SurConsentAbono { get; set; }
        public Byte SurConsentElectronic { get; set; }
        public int? SurPeriod { get; set; }
        public string SurToken { get; set; }
        public DateTime? SurDepositDate { get; set; }
        public string SurCode { get; set; }
        public DateTime? SecCreate { get; set; }
        public string TypePersonDocumentName { get; set; }
        public string NtpFullName { get; set; }
        public string WorkerPhoto { get; set; }
        public string Token { get; set; }

        public string Occupation { get; set; }
        public string TaxObligations { get; set; }
        public string Currency { get; set; }
        public decimal? NetIncome { get; set; }
        public string Address { get; set; }
        public string Department { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string CountryResidence { get; set; }
        public string CountryBirth { get; set; }
        public string CountryHome { get; set; }
        public string OtherNationalities { get; set; }
        public string Gender { get; set; }
        public string CivilStatus { get; set; }
        public string WorkPhone { get; set; }
        public string HomePhone { get; set; }
        public string PassportNumber { get; set; }
        public string Nationality { get; set; }
        public decimal? MountNeto { get; set; }

        public string SurExcel { get; set; }
        public string SurTxt { get; set; }

        public DateTime? SurDepositDateSunshine { get; set; }
    }
}