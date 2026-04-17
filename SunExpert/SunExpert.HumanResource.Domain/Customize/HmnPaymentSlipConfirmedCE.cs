using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnPaymentSlipConfirmedCE
    {
        public int PspID { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public string PspWeek { get; set; }
        public byte PspReceived { get; set; }
        public string TypePayrollName { get; set; }
        public string PspUserDNI { get; set; }
        public string PspFullName { get; set; }
        public string TypeTurnoName { get; set; }
        public string CrewName { get; set; }
        public string PspTypeName { get; set; }
        public int? CtrStatus { get; set; }
        public string CtrStatusName { get; set; }
        public string PspTypeDescription { get; set; }
        public DateTime? PspDateReceived { get; set; }
        public DateTime? SecCreate { get; set; }
    }
}
