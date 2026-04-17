using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnAccessRestrictionCE
    {
        public int AraID { get; set; }
        public DateTime? AraBeginDate { get; set; }
        public DateTime? AraEndDate { get; set; }
        public string AraReason { get; set; }
        public byte? AraStatus { get; set; }
        public int AreID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? SecCreate { get; set; }
        public byte? SecStatus { get; set; }

        public string AreName { get; set; }
    }
}
