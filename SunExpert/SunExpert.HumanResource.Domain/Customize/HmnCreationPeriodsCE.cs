using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnCreationPeriodsCE
    {
        public int PdsID { get; set; }
        public string PdsName { get; set; }
        public string PdsTypeName { get; set; }
        public string PdsStatusName { get; set; }
        public byte? PdsType { get; set; }
        public int? PdsAnio { get; set; }
        public int? PdsNum { get; set; }
        public byte? PdsStatus { get; set; }
        public DateTime? PdsDateBegin { get; set; }
        public DateTime? PdsDateEnd { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

    }
}
