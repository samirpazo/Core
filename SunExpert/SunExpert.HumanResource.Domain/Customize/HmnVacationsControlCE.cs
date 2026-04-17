using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnVacationsControlCE
    {
        public int VccID { get; set; }
        public int? VcdID { get; set; }
        public int? VctID { get; set; }
        public string NtpFullName { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public string VccMethodName { get; set; }
        public string VccStatusName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string TypePayrollName { get; set; }
        public DateTime? CtrAdmissionDate { get; set; }
        public DateTime? VcdDateInit { get; set; }
        public DateTime? VcdDateEnd { get; set; }
        public string VcdObservation { get; set; }
        public string VcdStatusName { get; set; }
        public string VctPeriod { get; set; }
        public int? AreID { get; set; }
        public int? TypePayroll { get; set; }
        public int? VcdDays { get; set; }
        public byte? VcdStatus { get; set; }
        public byte? VcdCheck { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public DateTime? VccDateInit { get; set; }
        public DateTime? VccDateEnd { get; set; }
        public int? VccDays { get; set; }
        public int? VccSemOMonth { get; set; }
        public DateTime? VccDatePay { get; set; }
        public int? VccMethod { get; set; }
        public string VccNumBallot { get; set; }
        public int? VccStatus { get; set; }
        public string VccAmountPaid { get; set; }
        public string VccObservation { get; set; }
    }
}
