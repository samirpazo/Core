using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnVacationsDetailCE
    {
        public int VcdID { get; set; }
        public int VctID { get; set; }
        public string NtpFullName { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime? CtrAdmissionDate { get; set; }
        public DateTime? VcdDateInit { get; set; }
        public DateTime? VcdDateEnd { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string VcdObservation { get; set; }
        public string VcdStatusName { get; set; }
        public string VctPeriod { get; set; }
        public int? AreID { get; set; }
        public int? VctPending { get; set; }
        public int? CorrelativeID { get; set; }
        public int? VctDays { get; set; }
        public int? TypePayroll { get; set; }
        public int? VcdDays { get; set; }
        public byte? VcdStatus { get; set; }
        public byte? VcdCheck { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
