using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnVacationsControlFilter
    {
        public string PrsDocumentNumber { get; set; }
        public int? PdsType { get; set; }
        public int? VccSemOMonth { get; set; }
        public DateTime? VccDatePay { get; set; }

    }
}
