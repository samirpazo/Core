using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnVacationsPrograming
    {
        public int VcpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string VcpPeriod { get; set; }
        public int VcpDays { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
