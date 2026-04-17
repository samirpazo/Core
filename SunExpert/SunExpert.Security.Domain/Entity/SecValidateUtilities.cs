using System;

namespace SunExpert.Security.Domain
{
    public class SecValidateUtilities
    {
        public byte? TypePersonDocument { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string PrsDniCheckDigit { get; set; }
        public DateTime NtpBirthDate { get; set; }
        public int? SurPeriod { get; set; }
    }
}
