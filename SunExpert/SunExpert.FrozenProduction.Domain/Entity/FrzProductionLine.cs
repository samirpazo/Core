using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzProductionLine
    {
        public int LncID { get; set; }
        //public int PdcID { get; set; }
        public int CecID { get; set; }
        public string LncDescription { get; set; }
        public int? typeCultive { get; set; }
        public int? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public int? LncState { get; set; }
    }
}
