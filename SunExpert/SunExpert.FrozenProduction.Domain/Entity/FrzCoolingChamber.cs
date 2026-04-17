using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCoolingChamber
    {
        public int CchID { get; set; }
        public string CchName { get; set; }
        public int? CchCapacity { get; set; }
        public int MtsID { get; set; }
        public byte? CchStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
