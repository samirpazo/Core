using System;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsRequirementPermit
    {
        public int PerID { get; set; }
        public int UsrID { get; set; }
        public int CceID { get; set; }
        public int BslID { get; set; }
        public byte? TypeCost { get; set; }
        public byte? PerStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
