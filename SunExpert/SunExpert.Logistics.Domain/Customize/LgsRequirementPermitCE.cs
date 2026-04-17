using System;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsRequirementPermitCE
    {
        public int? PerID { get; set; }
        public int? CceID { get; set; }
        public int? BslID { get; set; }
        public byte? TypeCost { get; set; }
        public byte? PerStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrID { get; set; }
        public int? AreID { get; set; }
        public string NtpFullName { get; set; }
        public String AreName { get; set; }
        public string CceName { get; set; }
        public string BslName { get; set; }
        public string TypeCostName { get; set; }
        public string UserName { get; set; }
    }
}
