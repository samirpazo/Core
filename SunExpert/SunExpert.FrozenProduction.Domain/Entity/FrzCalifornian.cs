using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCalifornian
    {
        public int ClfID { get; set; }
        public string ClfName { get; set; }
        public int ClfCapacity { get; set; }
        public byte ClfStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public int MtsID { get; set; }
        public byte? ChangeState { get; set; }
    }
}
