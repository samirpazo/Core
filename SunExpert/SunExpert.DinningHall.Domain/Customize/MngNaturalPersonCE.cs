using System.Collections.Generic;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class MngNaturalPersonCE
    {
        public int? NtpID { get; set; }
        public string NtpName { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string NtpDocumentNumber { get; set; }
        public virtual List<MealConsumptionCE> reserves { get; set; }
    }
}
