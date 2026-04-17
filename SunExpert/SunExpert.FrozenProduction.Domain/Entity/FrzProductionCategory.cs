using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzProductionCategory
    {
        public int PdcID { get; set; }
        public string PdcDescription { get; set; }
        public int typeCultive { get; set; }
        public int? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int TypeFreezing { get; set; }
        public byte PdcState { get; set; }
    }
}
