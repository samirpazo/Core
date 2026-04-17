using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingSealersBag
    {
        public int PsbID { get; set; }
        public string PsbDescription { get; set; }
        public int PsbStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int SecStatus { get; set; }
        public int UsrCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrUpdate { get; set; }
        public int PloID { get; set; }
        //public int? returnbags { get; set; }
        //public int? TypePacking { get; set; }
        //public string TraceabilityID { get; set; }
    }
}
